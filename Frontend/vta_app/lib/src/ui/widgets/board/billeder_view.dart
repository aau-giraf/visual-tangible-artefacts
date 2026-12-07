import 'dart:convert';
import 'dart:typed_data';

import 'package:flutter/material.dart';
import 'package:get_it/get_it.dart';
import 'package:shared_preferences/shared_preferences.dart';
import 'package:vta_app/src/controllers/artifact_controller.dart';
import 'package:vta_app/src/modelsDTOs/artefact.dart';
import 'package:vta_app/src/modelsDTOs/category.dart';
import 'package:vta_app/src/singletons/token.dart';
import 'package:vta_app/src/singletons/user_info.dart';
import 'package:vta_app/src/ui/widgets/board/add_item_popup.dart';
import 'package:vta_app/src/ui/widgets/board/board_artifact.dart';
import 'package:vta_app/src/utilities/data/data_repository.dart';
import 'package:vta_app/src/controllers/artifact_board_controller.dart';
import 'package:vta_app/src/ui/widgets/board/add_to_board_dialog.dart';

const Color _viewBackground = Color(0xFFFBF7F4);
const Color _underlineColor = Color(0xFFFEC377); // same as the panel title
const Color _plusColor = Color(0xFFF59E3D);

class BillederView extends StatefulWidget {
  const BillederView({
    super.key,
    required this.isOpen,
    required this.artefactController,
    required this.boardController,
    required this.onClose,
    this.borderRadius = BorderRadius.zero,
  });

  final bool isOpen;
  final ArtefactController artefactController;
  final ArtifactBoardController boardController;
  final VoidCallback onClose; // closes the whole hub
  final BorderRadius borderRadius;

  @override
  State<BillederView> createState() => _BillederViewState();
}

class _BillederViewState extends State<BillederView> {
  final TextEditingController _searchController = TextEditingController();
  final ScrollController _foldersScroll = ScrollController();
  final ScrollController _picturesScroll = ScrollController();
  final SharedPreferencesAsync _prefs = SharedPreferencesAsync();

  Category? _openCategory;
  String _query = '';

  // Folder order, saved on this device (list of category ids)
  List<String> _order = [];
  bool _moveMode = false;

  String get _orderKey =>
      'category_order_${GetIt.I.get<UserInfo>().userId ?? 'default'}';

  @override
  void initState() {
    super.initState();
    _loadOrder();
  }

  @override
  void didUpdateWidget(BillederView oldWidget) {
    super.didUpdateWidget(oldWidget);
    // Always start on the folder list when the view is opened
    if (!oldWidget.isOpen && widget.isOpen) {
      _openCategory = null;
      _query = '';
      _moveMode = false;
      _searchController.clear();
    }
  }

  @override
  void dispose() {
    _searchController.dispose();
    _foldersScroll.dispose();
    _picturesScroll.dispose();
    super.dispose();
  }

  Map<String, String> _headers() => {
        'Authorization': 'Bearer ${GetIt.instance.get<Token>().value}',
      };

  // --- Folder order (local) ---

  Future<void> _loadOrder() async {
    try {
      final raw = await _prefs.getString(_orderKey);
      if (raw == null) return;
      final decoded = jsonDecode(raw) as List;
      if (!mounted) return;
      setState(() => _order = decoded.map((e) => e.toString()).toList());
    } catch (_) {
      // No saved order, keep the default
    }
  }

  Future<void> _saveOrder() async {
    try {
      await _prefs.setString(_orderKey, jsonEncode(_order));
    } catch (_) {
      // Not critical, the order just won't be remembered
    }
  }

  // Saved order first; folders without a saved position go at the end
  List<Category> _applyOrder(List<Category> categories) {
    final byId = <String, Category>{
      for (final c in categories)
        if (c.categoryId != null) c.categoryId!: c,
    };

    final ordered = <Category>[];
    final used = <String>{};
    for (final id in _order) {
      final category = byId[id];
      if (category != null) {
        ordered.add(category);
        used.add(id);
      }
    }
    for (final category in categories) {
      if (category.categoryId == null || !used.contains(category.categoryId)) {
        ordered.add(category);
      }
    }
    return ordered;
  }

  void _moveCategory(List<Category> ordered, int index, int delta) {
    final target = index + delta;
    if (target < 0 || target >= ordered.length) return;

    final ids = ordered.map((c) => c.categoryId ?? '').toList();
    final temp = ids[index];
    ids[index] = ids[target];
    ids[target] = temp;

    setState(() => _order = ids);
    _saveOrder();
  }

  // Look the open category up again so new pictures show up
  Category? _currentCategory(List<Category> categories) {
    final open = _openCategory;
    if (open == null) return null;
    for (final category in categories) {
      if (category.categoryId == open.categoryId) return category;
    }
    return open;
  }

  @override
  Widget build(BuildContext context) {
    final wide = MediaQuery.of(context).size.width > 600;

    return Material(
      color: _viewBackground,
      borderRadius: widget.borderRadius,
      clipBehavior: Clip.antiAlias,
      child: ListenableBuilder(
        listenable: widget.artefactController,
        builder: (context, _) {
          final categories = widget.artefactController.categories ?? [];
          final open = _currentCategory(categories);

          return Padding(
            padding: EdgeInsets.fromLTRB(
                wide ? 24 : 12, wide ? 16 : 10, wide ? 16 : 8, 12),
            child: Column(
              children: [
                open == null ? _buildFolderHeader() : _buildPictureHeader(open),
                const SizedBox(height: 12),
                Expanded(
                  child: open == null
                      ? _buildFolderGrid(categories)
                      : _buildPictureGrid(open),
                ),
              ],
            ),
          );
        },
      ),
    );
  }

  // --- Folder level: [+] [search] [X] ---

  Widget _buildFolderHeader() {
    if (_moveMode) {
      return SizedBox(
        height: 40,
        child: Row(
          children: [
            const Expanded(
              child: Text(
                'Flyt kategorier',
                style: TextStyle(fontSize: 18, color: Colors.black87),
              ),
            ),
            TextButton(
              onPressed: () => setState(() => _moveMode = false),
              child: const Text('Færdig'),
            ),
            const SizedBox(width: 6),
            IconButton(
              tooltip: 'Luk',
              iconSize: 28,
              icon: const Icon(Icons.close),
              onPressed: widget.onClose,
            ),
          ],
        ),
      );
    }

    final searchBorder = OutlineInputBorder(
      borderRadius: BorderRadius.circular(20),
      borderSide: const BorderSide(color: Color(0xFFE0E0E0)),
    );

    return SizedBox(
      height: 40,
      child: Row(
        children: [
          Tooltip(
            message: 'Opret ny kategori',
            child: Material(
              color: Colors.black,
              borderRadius: BorderRadius.circular(6),
              clipBehavior: Clip.antiAlias,
              child: InkWell(
                onTap: () => widget.artefactController.newCategory(context),
                child: const SizedBox(
                  width: 32,
                  height: 32,
                  child: Icon(Icons.add, color: Colors.white, size: 20),
                ),
              ),
            ),
          ),
          const SizedBox(width: 10),
          Expanded(
            child: TextField(
              controller: _searchController,
              onChanged: (value) => setState(() => _query = value),
              decoration: InputDecoration(
                isDense: true,
                hintText: 'Søg',
                hintStyle: const TextStyle(fontSize: 13, color: Colors.black45),
                prefixIcon: const Icon(Icons.search, size: 18),
                filled: true,
                fillColor: Colors.white,
                contentPadding: const EdgeInsets.symmetric(vertical: 8),
                border: searchBorder,
                enabledBorder: searchBorder,
                focusedBorder: searchBorder,
              ),
            ),
          ),
          const SizedBox(width: 6),
          IconButton(
            tooltip: 'Luk',
            iconSize: 28,
            icon: const Icon(Icons.close),
            onPressed: widget.onClose,
          ),
        ],
      ),
    );
  }

  Widget _buildFolderGrid(List<Category> categories) {
    final ordered = _applyOrder(categories);
    final query = _query.trim().toLowerCase();

    // While moving, show everything so the arrows move within the full list
    final visible = _moveMode
        ? ordered
        : ordered
            .where((c) => (c.name ?? '').toLowerCase().contains(query))
            .toList();

    if (visible.isEmpty) {
      return Center(
        child: Text(
          categories.isEmpty
              ? 'Ingen kategorier endnu. Tryk på + for at oprette en.'
              : 'Ingen kategorier fundet',
          textAlign: TextAlign.center,
          style: const TextStyle(color: Colors.black54),
        ),
      );
    }

    return LayoutBuilder(
      builder: (context, constraints) {
        final columns = (constraints.maxWidth / 130).floor().clamp(2, 5);

        return Scrollbar(
          controller: _foldersScroll,
          thumbVisibility: true,
          child: GridView.builder(
            controller: _foldersScroll,
            padding: const EdgeInsets.only(right: 12),
            gridDelegate: SliverGridDelegateWithFixedCrossAxisCount(
              crossAxisCount: columns,
              crossAxisSpacing: 8,
              mainAxisSpacing: 8,
            ),
            itemCount: visible.length,
            itemBuilder: (context, index) {
              final category = visible[index];
              return _FolderTile(
                name: category.name ?? '',
                moveMode: _moveMode,
                canMoveLeft: index > 0,
                canMoveRight: index < visible.length - 1,
                onMoveLeft: () => _moveCategory(visible, index, -1),
                onMoveRight: () => _moveCategory(visible, index, 1),
                onTap: () {
                  widget.artefactController.trackCategoryUsage(
                      category.categoryId!,
                      context: context);
                  setState(() => _openCategory = category);
                },
                onLongPress: () => _showCategoryOptions(category),
              );
            },
          ),
        );
      },
    );
  }

  // --- Picture level: centered title + back button ---

  Widget _buildPictureHeader(Category open) {
    return SizedBox(
      height: 40,
      child: Stack(
        alignment: Alignment.center,
        children: [
          Padding(
            padding: const EdgeInsets.symmetric(horizontal: 48),
            child: Container(
              padding: const EdgeInsets.only(left: 16, right: 16, bottom: 2),
              decoration: const BoxDecoration(
                border: Border(
                  bottom: BorderSide(color: _underlineColor, width: 1),
                ),
              ),
              child: Text(
                open.name ?? '',
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: const TextStyle(fontSize: 20, color: Colors.black87),
              ),
            ),
          ),
          Positioned(
            right: 0,
            child: Tooltip(
              message: 'Tilbage',
              child: Material(
                color: const Color(0xFFBDBDBD),
                borderRadius: BorderRadius.circular(6),
                clipBehavior: Clip.antiAlias,
                child: InkWell(
                  onTap: () => setState(() => _openCategory = null),
                  child: const SizedBox(
                    width: 32,
                    height: 32,
                    child: Icon(Icons.keyboard_return,
                        size: 20, color: Colors.black87),
                  ),
                ),
              ),
            ),
          ),
        ],
      ),
    );
  }

  Widget _buildPictureGrid(Category category) {
    final artefacts = category.artefacts ?? [];
    final headers = _headers();

    return LayoutBuilder(
      builder: (context, constraints) {
        final columns = (constraints.maxWidth / 130).floor().clamp(2, 5);

        return Scrollbar(
          controller: _picturesScroll,
          thumbVisibility: true,
          child: GridView.builder(
            controller: _picturesScroll,
            padding: const EdgeInsets.only(right: 12),
            gridDelegate: SliverGridDelegateWithFixedCrossAxisCount(
              crossAxisCount: columns,
              crossAxisSpacing: 10,
              mainAxisSpacing: 10,
              childAspectRatio: 0.95,
            ),
            itemCount: artefacts.length + 1, // +1 for the add tile
            itemBuilder: (context, index) {
              if (index == 0) return _buildAddPictureTile(category);

              final artefact = artefacts[index - 1];
              return _PictureTile(
                imageUrl: artefact.imageUrl,
                name: artefact.name,
                headers: headers,
                onTap: () => _addToBoard(artefact),
                onLongPress: () => _confirmDeletePicture(artefact),
              );
            },
          ),
        );
      },
    );
  }

  Widget _buildAddPictureTile(Category category) {
    return Material(
      color: Colors.white,
      borderRadius: BorderRadius.circular(4),
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: () => widget.artefactController
            .newArtifact(context, category.categoryId!),
        child: const Center(
          child: Icon(Icons.add_circle_outline, color: _plusColor, size: 36),
        ),
      ),
    );
  }

    Future<void> _addToBoard(Artefact artefact) async {
    final added = await showAddToBoardDialog(
      context,
      controller: widget.boardController,
      artefact: BoardArtefact.fromArtefact(artefact, headers: _headers()),
      name: artefact.name,
      imageUrl: artefact.imageUrl,
      headers: _headers(),
    );
    if (!added || !mounted) return;
    // Stay on the pictures page, just confirm where the picture went
    final messenger = ScaffoldMessenger.of(context);
    messenger.hideCurrentSnackBar();
    messenger.showSnackBar(
      SnackBar(
        content: Text(
          'Tilføjet til "${widget.boardController.activeBoard.title}"',
        ),
        duration: const Duration(seconds: 2),
        behavior: SnackBarBehavior.floating,
      ),
    );
  }

  // --- Edit / move / delete ---

  void _showCategoryOptions(Category category) {
    showDialog(
      context: context,
      builder: (dialogContext) => SimpleDialog(
        title: Text(category.name ?? ''),
        children: [
          SimpleDialogOption(
            onPressed: () {
              Navigator.pop(dialogContext);
              _showEditCategoryPopup(category);
            },
            child: const Row(
              children: [
                Icon(Icons.edit, color: Colors.blue),
                SizedBox(width: 12),
                Text('Rediger', style: TextStyle(color: Colors.blue)),
              ],
            ),
          ),
          SimpleDialogOption(
            onPressed: () {
              Navigator.pop(dialogContext);
              setState(() => _moveMode = true);
            },
            child: const Row(
              children: [
                Icon(Icons.swap_horiz, color: Colors.green),
                SizedBox(width: 12),
                Text('Flyt', style: TextStyle(color: Colors.green)),
              ],
            ),
          ),
          SimpleDialogOption(
            onPressed: () {
              Navigator.pop(dialogContext);
              _confirmDeleteCategory(category);
            },
            child: const Row(
              children: [
                Icon(Icons.delete, color: Colors.red),
                SizedBox(width: 12),
                Text('Slet', style: TextStyle(color: Colors.red)),
              ],
            ),
          ),
        ],
      ),
    );
  }

        void _showEditCategoryPopup(Category category) {
    showDialog(
      context: context,
      barrierColor: Colors.black.withValues(alpha: 0.75),
      builder: (BuildContext dialogContext) {
        return AddItemPopup(
          isCategory: true,
          title: 'Rediger kategori',
          category: category,
          onSubmit: (String name, Uint8List? imageBytes,
              Uint8List? soundBytes) async {
            final messenger = ScaffoldMessenger.of(context);

            final updated = Category(
              categoryId: category.categoryId,
              name: name,
              userId: GetIt.I.get<UserInfo>().userId,
              categoryIndex: category.categoryIndex,
              image: imageBytes,
            );

            try {
              final ok = await ArtifactRepository().updateCategory(
                updated,
                token: GetIt.I.get<Token>().value!,
              );
              if (!ok) throw Exception('Serveren afviste ændringen');
            } catch (e) {
              messenger.showSnackBar(
                SnackBar(content: Text('Kunne ikke opdatere kategorien: $e')),
              );
              return;
            }

            if (!mounted) return;
            await widget.artefactController.updateArtifacts(context: context);
            if (!mounted) return;
            // updateArtifacts doesn't notify its listeners, so redraw here
            setState(() {});
          },
        );
      },
    );
  }
  void _confirmDeleteCategory(Category category) {
    final pictureCount = category.artefacts?.length ?? 0;

    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Slet kategori?'),
        content: Text(
          pictureCount == 0
              ? 'Er du sikker på at du vil slette "${category.name ?? ''}"?'
              : '"${category.name ?? ''}" indeholder $pictureCount billede(r). '
                  'De bliver også slettet. Dette kan ikke fortrydes.',
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext),
            child: const Text('Nej'),
          ),
          TextButton(
            onPressed: () async {
              Navigator.pop(dialogContext);
              await _deleteCategoryWithPictures(category);
            },
            child: const Text('Ja', style: TextStyle(color: Colors.red)),
          ),
        ],
      ),
    );
  }

  Future<void> _deleteCategoryWithPictures(Category category) async {
    final controller = widget.artefactController;
    // Copy the list first: deleting changes the category's own list
    final artefacts = List<Artefact>.from(category.artefacts ?? []);

    for (final artefact in artefacts) {
      await controller.deleteArtefact(context, artefact);
      if (!mounted) return;
    }

    await controller.deleteCategory(category, context);
    if (!mounted) return;
    await controller.updateArtifacts(context: context);
  }

  void _confirmDeletePicture(Artefact artefact) {
    showDialog(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Slet billede?'),
        content:
            Text('Er du sikker på at du vil slette "${artefact.name ?? ''}"?'),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext),
            child: const Text('Nej'),
          ),
          TextButton(
            onPressed: () async {
              Navigator.pop(dialogContext);
              await widget.artefactController.deleteArtefact(context, artefact);
              if (!mounted) return;
              await widget.artefactController.updateArtifacts(context: context);
            },
            child: const Text('Ja', style: TextStyle(color: Colors.red)),
          ),
        ],
      ),
    );
  }
}

class _FolderTile extends StatelessWidget {
  const _FolderTile({
    required this.name,
    required this.onTap,
    required this.onLongPress,
    required this.moveMode,
    required this.canMoveLeft,
    required this.canMoveRight,
    required this.onMoveLeft,
    required this.onMoveRight,
  });

  final String name;
  final VoidCallback onTap;
  final VoidCallback onLongPress;
  final bool moveMode;
  final bool canMoveLeft;
  final bool canMoveRight;
  final VoidCallback onMoveLeft;
  final VoidCallback onMoveRight;

  @override
  Widget build(BuildContext context) {
    return InkWell(
      onTap: moveMode ? null : onTap,
      onLongPress: moveMode ? null : onLongPress,
      borderRadius: BorderRadius.circular(10),
      child: Column(
        children: [
          Expanded(
            child: FittedBox(
              fit: BoxFit.contain,
              child: const Icon(
                Icons.folder_outlined,
                size: 100,
                color: Colors.black,
              ),
            ),
          ),
          const SizedBox(height: 2),
          Text(
            name,
            maxLines: 1,
            overflow: TextOverflow.ellipsis,
            style: const TextStyle(fontSize: 16, color: Colors.black87),
          ),
          if (moveMode) ...[
            const SizedBox(height: 4),
            Row(
              mainAxisAlignment: MainAxisAlignment.center,
              children: [
                _ArrowButton(
                  icon: Icons.arrow_back,
                  onTap: canMoveLeft ? onMoveLeft : null,
                ),
                const SizedBox(width: 8),
                _ArrowButton(
                  icon: Icons.arrow_forward,
                  onTap: canMoveRight ? onMoveRight : null,
                ),
              ],
            ),
          ],
        ],
      ),
    );
  }
}

class _ArrowButton extends StatelessWidget {
  const _ArrowButton({required this.icon, required this.onTap});

  final IconData icon;
  final VoidCallback? onTap; // null = disabled (already at the end)

  @override
  Widget build(BuildContext context) {
    return Material(
      color: onTap == null ? Colors.black12 : Colors.black,
      shape: const CircleBorder(),
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: onTap,
        child: SizedBox(
          width: 28,
          height: 28,
          child: Icon(icon, size: 16, color: Colors.white),
        ),
      ),
    );
  }
}

class _PictureTile extends StatelessWidget {
  const _PictureTile({
    required this.imageUrl,
    required this.name,
    required this.headers,
    required this.onTap,
    required this.onLongPress,
  });

  final String? imageUrl;
  final String? name;
  final Map<String, String> headers;
  final VoidCallback onTap;
  final VoidCallback onLongPress;

  @override
  Widget build(BuildContext context) {
    final hasImage = imageUrl != null && imageUrl!.isNotEmpty;

    return Material(
      color: Colors.white,
      borderRadius: BorderRadius.circular(4),
      clipBehavior: Clip.antiAlias,
      child: InkWell(
        onTap: onTap,
        onLongPress: onLongPress,
        child: Padding(
          padding: const EdgeInsets.all(6),
          child: Column(
            children: [
              Text(
                name ?? '',
                maxLines: 1,
                overflow: TextOverflow.ellipsis,
                style: const TextStyle(fontSize: 12, color: Colors.black87),
              ),
              const SizedBox(height: 4),
              Expanded(
                child: hasImage
                    ? Image.network(
                        imageUrl!,
                        headers: headers,
                        fit: BoxFit.contain,
                        errorBuilder: (_, __, ___) => const Icon(
                            Icons.broken_image,
                            color: Colors.black26),
                      )
                    : const SizedBox.shrink(),
              ),
            ],
          ),
        ),
      ),
    );
  }
}
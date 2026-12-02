import 'package:flutter/material.dart';
import 'package:vta_app/src/controllers/artifact_board_controller.dart';
import 'package:vta_app/src/ui/widgets/board/board_artifact.dart';

const Color _plusButtonColor = Color(0xFF1E1E1E);

/// Asks which board a picture should be added to.
/// Returns true if the picture was added to a board.
Future<bool> showAddToBoardDialog(
  BuildContext context, {
  required ArtifactBoardController controller,
  required BoardArtefact artefact,
  required String? name,
  required String? imageUrl,
  required Map<String, String> headers,
}) async {
  final result = await showDialog<bool>(
    context: context,
    barrierColor: Colors.black.withValues(alpha: 0.5),
    builder: (dialogContext) => _AddToBoardDialog(
      controller: controller,
      artefact: artefact,
      name: name,
      imageUrl: imageUrl,
      headers: headers,
    ),
  );
  return result == true;
}

class _AddToBoardDialog extends StatelessWidget {
  const _AddToBoardDialog({
    required this.controller,
    required this.artefact,
    required this.name,
    required this.imageUrl,
    required this.headers,
  });

  final ArtifactBoardController controller;
  final BoardArtefact artefact;
  final String? name;
  final String? imageUrl;
  final Map<String, String> headers;

  static const double _tileWidth = 148;
  static const double _cardHeight = 80;

  @override
  Widget build(BuildContext context) {
    final boards = controller.availableBoards;
    final hasImage = imageUrl != null && imageUrl!.isNotEmpty;

    return Dialog(
      backgroundColor: Colors.white,
      insetPadding: const EdgeInsets.all(24),
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(28)),
      child: ConstrainedBox(
        constraints: BoxConstraints(
          maxWidth: 560,
          maxHeight: MediaQuery.of(context).size.height * 0.9,
        ),
        child: Stack(
          children: [
            SingleChildScrollView(
              child: Padding(
                padding: const EdgeInsets.fromLTRB(28, 20, 28, 24),
                child: Column(
                  mainAxisSize: MainAxisSize.min,
                  children: [
                    if ((name ?? '').isNotEmpty)
                      Text(
                        name!,
                        textAlign: TextAlign.center,
                        style: const TextStyle(
                            fontSize: 16, color: Colors.black87),
                      ),
                    const SizedBox(height: 6),
                    SizedBox(
                      height: 110,
                      child: hasImage
                          ? Image.network(
                              imageUrl!,
                              headers: headers,
                              fit: BoxFit.contain,
                              errorBuilder: (_, __, ___) =>
                                  const SizedBox.shrink(),
                            )
                          : const SizedBox.shrink(),
                    ),
                    const SizedBox(height: 16),
                    const Text(
                      'Tilføj til board',
                      style: TextStyle(fontSize: 26, color: Colors.black87),
                    ),
                    const SizedBox(height: 20),
                    Wrap(
                      spacing: 16,
                      runSpacing: 14,
                      children: [
                        for (final board in boards)
                          _buildBoardTile(context, board.id, board.title),
                        _buildNewBoardButton(context),
                      ],
                    ),
                  ],
                ),
              ),
            ),

            // Close (X)
            Positioned(
              top: 8,
              right: 8,
              child: IconButton(
                tooltip: 'Luk',
                iconSize: 28,
                icon: const Icon(Icons.close),
                onPressed: () => Navigator.pop(context, false),
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _buildBoardTile(BuildContext context, String boardId, String title) {
    return SizedBox(
      width: _tileWidth,
      child: Column(
        children: [
          SizedBox(
            height: _cardHeight,
            child: Material(
              color: Colors.white,
              elevation: 3,
              borderRadius: BorderRadius.circular(8),
              clipBehavior: Clip.antiAlias,
              child: InkWell(
                onTap: () {
                  controller.addArtifactToBoard(boardId, artefact);
                  Navigator.pop(context, true);
                },
                child: Padding(
                  padding: const EdgeInsets.all(8),
                  child: CustomPaint(
                    size: Size.infinite,
                    painter: _BoardGridPainter(),
                  ),
                ),
              ),
            ),
          ),
          const SizedBox(height: 4),
          Text(
            title,
            maxLines: 1,
            overflow: TextOverflow.ellipsis,
            textAlign: TextAlign.center,
            style: const TextStyle(fontSize: 18, color: Colors.black87),
          ),
        ],
      ),
    );
  }

  Widget _buildNewBoardButton(BuildContext context) {
    return SizedBox(
      width: _tileWidth,
      height: _cardHeight,
      child: Center(
        child: Tooltip(
          message: 'Ny tavle',
          child: Material(
            color: _plusButtonColor,
            borderRadius: BorderRadius.circular(6),
            clipBehavior: Clip.antiAlias,
            child: InkWell(
              onTap: () => _createAndAdd(context),
              child: const SizedBox(
                width: 48,
                height: 48,
                child: Icon(Icons.add, color: Colors.white, size: 28),
              ),
            ),
          ),
        ),
      ),
    );
  }

  Future<void> _createAndAdd(BuildContext context) async {
    final title = await _askForTitle(context);
    if (title == null || !context.mounted) return;

    controller.createBoard(title); // creates the board and switches to it
    controller.addArtifactToCurrentBoard(artefact);
    Navigator.pop(context, true);
  }

  Future<String?> _askForTitle(BuildContext context) {
    final textController = TextEditingController();
    return showDialog<String>(
      context: context,
      builder: (dialogContext) => AlertDialog(
        title: const Text('Ny Tavle'),
        content: TextField(
          controller: textController,
          autofocus: true,
          decoration: const InputDecoration(
            labelText: 'Titel',
            hintText: 'F.eks. Fælles, Pædagog',
          ),
        ),
        actions: [
          TextButton(
            onPressed: () => Navigator.pop(dialogContext),
            child: const Text('Annuller'),
          ),
          ElevatedButton(
            onPressed: () {
              final text = textController.text.trim();
              if (text.isNotEmpty) Navigator.pop(dialogContext, text);
            },
            child: const Text('Opret'),
          ),
        ],
      ),
    );
  }
}

// Placeholder thumbnail: the grid lines from the Figma cards
class _BoardGridPainter extends CustomPainter {
  @override
  void paint(Canvas canvas, Size size) {
    final paint = Paint()
      ..color = const Color(0xFF9E9E9E)
      ..strokeWidth = 1;

    for (int i = 0; i <= 4; i++) {
      final x = size.width * i / 4;
      canvas.drawLine(Offset(x, 0), Offset(x, size.height), paint);
    }
    for (int i = 1; i < 4; i++) {
      final y = size.height * i / 4;
      canvas.drawLine(Offset(0, y), Offset(size.width, y), paint);
    }
  }

  @override
  bool shouldRepaint(covariant CustomPainter oldDelegate) => false;
}
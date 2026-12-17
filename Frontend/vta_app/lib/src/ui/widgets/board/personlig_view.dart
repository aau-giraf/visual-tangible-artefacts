import 'package:flutter/material.dart';

const Color _viewBackground = Color(0xFFFBF8F5);
const Color _selectedColor = Color(0xFFF59E3D);
const Color _optionColor = Color(0xFF757575);

class PersonligView extends StatefulWidget {
  const PersonligView({
    super.key,
    required this.onClose,
    this.borderRadius = BorderRadius.zero,
  });

  final VoidCallback onClose; // closes the whole hub
  final BorderRadius borderRadius;

  @override
  State<PersonligView> createState() => _PersonligViewState();
}

class _PersonligViewState extends State<PersonligView> {
  // Only local for now: nothing is saved or applied yet
  String _language = 'Dansk';
  String _theme = 'Lys';

  @override
  Widget build(BuildContext context) {
    final wide = MediaQuery.of(context).size.width > 600;

    return Material(
      color: _viewBackground,
      borderRadius: widget.borderRadius,
      clipBehavior: Clip.antiAlias,
      child: Stack(
        children: [
          Padding(
            padding: EdgeInsets.fromLTRB(wide ? 32 : 16, wide ? 28 : 20, 64, 16),
            child: SingleChildScrollView(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  _Section(
                    title: 'Sprog',
                    options: const ['Dansk', 'Engelsk'],
                    selected: _language,
                    onSelected: (value) => setState(() => _language = value),
                  ),
                  SizedBox(height: wide ? 32 : 24),
                  _Section(
                    title: 'Farvetema',
                    options: const ['Lys', 'Mørk'],
                    selected: _theme,
                    onSelected: (value) => setState(() => _theme = value),
                  ),
                ],
              ),
            ),
          ),

          // Close (X)
          Positioned(
            top: 4,
            right: 4,
            child: IconButton(
              tooltip: 'Luk',
              iconSize: 28,
              icon: const Icon(Icons.close),
              onPressed: widget.onClose,
            ),
          ),
        ],
      ),
    );
  }
}

class _Section extends StatelessWidget {
  const _Section({
    required this.title,
    required this.options,
    required this.selected,
    required this.onSelected,
  });

  final String title;
  final List<String> options;
  final String selected;
  final ValueChanged<String> onSelected;

  @override
  Widget build(BuildContext context) {
    final wide = MediaQuery.of(context).size.width > 600;

    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        Text(
          title,
          style: TextStyle(fontSize: wide ? 22 : 18, color: Colors.black87),
        ),
        const SizedBox(height: 6),
        for (final option in options)
          InkWell(
            onTap: () => onSelected(option),
            borderRadius: BorderRadius.circular(6),
            child: Padding(
              padding: const EdgeInsets.fromLTRB(12, 6, 12, 6),
              child: Text(
                option,
                style: TextStyle(
                  fontSize: wide ? 16 : 14,
                  color: option == selected ? _selectedColor : _optionColor,
                ),
              ),
            ),
          ),
      ],
    );
  }
}
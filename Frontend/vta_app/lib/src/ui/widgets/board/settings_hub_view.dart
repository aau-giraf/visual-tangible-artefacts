import 'package:flutter/material.dart';
import 'package:vta_app/src/settings/settings_controller.dart';
import 'package:vta_app/src/settings/settings_view.dart';

const Color _viewBackground = Color(0xFFFBF7F4);

class SettingsHubView extends StatelessWidget {
  const SettingsHubView({
    super.key,
    required this.controller,
    required this.onClose,
    this.borderRadius = BorderRadius.zero,
  });

  final SettingsController controller;
  final VoidCallback onClose; // closes the whole hub
  final BorderRadius borderRadius;

  @override
  Widget build(BuildContext context) {
    final wide = MediaQuery.of(context).size.width > 600;

    return Material(
      color: _viewBackground,
      borderRadius: borderRadius,
      clipBehavior: Clip.antiAlias,
      child: Stack(
        children: [
          Padding(
            padding: EdgeInsets.fromLTRB(wide ? 24 : 12, wide ? 16 : 10, 64, 12),
            child: SettingsContent(controller: controller),
          ),

          // Close (X)
          Positioned(
            top: 4,
            right: 4,
            child: IconButton(
              tooltip: 'Luk',
              iconSize: 28,
              icon: const Icon(Icons.close),
              onPressed: onClose,
            ),
          ),
        ],
      ),
    );
  }
}
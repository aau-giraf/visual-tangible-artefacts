import 'package:flutter/material.dart';
import 'package:vta_app/src/ui/widgets/board/board_artifact.dart';

const Color _cream = Color(0xFFFBF7F4);
const Color _border = Color(0xFFE3DDD7);
const Color _orange = Color(0xFFF59E3D);

/// Round-cornered toggle in the top-right corner of the board box.
class SentenceToggleButton extends StatelessWidget {
  const SentenceToggleButton({
    super.key,
    required this.size,
    required this.isOpen,
    required this.onPressed,
  });

  final double size;
  final bool isOpen;
  final VoidCallback onPressed;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: size,
      height: size,
      child: Material(
        color: _cream,
        elevation: 2,
        borderRadius: BorderRadius.circular(14),
        child: InkWell(
          borderRadius: BorderRadius.circular(14),
          onTap: onPressed,
          child: Container(
            decoration: BoxDecoration(
              borderRadius: BorderRadius.circular(14),
              border: Border.all(
                color: isOpen ? _orange : _border,
                width: isOpen ? 2 : 1,
              ),
            ),
            child: const Icon(Icons.volume_up_outlined, size: 50),
          ),
        ),
      ),
    );
  }
}

/// The bar that slides down at the top of the board box.
/// Pictures dragged onto the field are added to the sentence.
class SentenceBar extends StatefulWidget {
  const SentenceBar({
    super.key,
    required this.height,
    required this.words,
    required this.onAdd,
    this.onSpeak,
    this.onBackspace,
  });

  final double height;
  final List<BoardArtefact> words;
  final void Function(BoardArtefact artefact) onAdd;
  final VoidCallback? onSpeak;
  final VoidCallback? onBackspace;

  @override
  State<SentenceBar> createState() => _SentenceBarState();
}

class _SentenceBarState extends State<SentenceBar> {
  final ScrollController _scroll = ScrollController();

  @override
  void didUpdateWidget(covariant SentenceBar oldWidget) {
    super.didUpdateWidget(oldWidget);
    // Keep the newest word (and the cursor) in view.
    WidgetsBinding.instance.addPostFrameCallback((_) {
      if (_scroll.hasClients) {
        _scroll.animateTo(
          _scroll.position.maxScrollExtent,
          duration: const Duration(milliseconds: 150),
          curve: Curves.easeOut,
        );
      }
    });
  }

  @override
  void dispose() {
    _scroll.dispose();
    super.dispose();
  }

  @override
  Widget build(BuildContext context) {
    final height = widget.height;

    return SizedBox(
      height: height,
      child: Row(
        crossAxisAlignment: CrossAxisAlignment.stretch,
        children: [
          _BarButton(
            icon: Icons.volume_up_outlined,
            tooltip: 'Læs sætning op',
            size: height,
            onTap: widget.onSpeak,
          ),
          const SizedBox(width: 10),
          Expanded(
            child: DragTarget<BoardArtefact>(
              onAcceptWithDetails: (details) => widget.onAdd(details.data),
              builder: (context, candidateData, rejectedData) {
                final hovering = candidateData.isNotEmpty;
                return Material(
                  color: _cream,
                  elevation: 2,
                  borderRadius: BorderRadius.circular(8),
                  child: Container(
                    decoration: BoxDecoration(
                      borderRadius: BorderRadius.circular(8),
                      border: hovering
                          ? Border.all(color: _orange, width: 2)
                          : null,
                    ),
                    child: ListView(
                      controller: _scroll,
                      scrollDirection: Axis.horizontal,
                      padding: const EdgeInsets.symmetric(horizontal: 10),
                      children: [
                        for (final word in widget.words)
                          _SentenceWord(artefact: word, barHeight: height),
                        // The cursor, always after the last word.
                        Center(
                          child: Container(
                            width: 1.5,
                            height: height * 0.55,
                            margin: const EdgeInsets.only(left: 4),
                            color: Colors.black54,
                          ),
                        ),
                      ],
                    ),
                  ),
                );
              },
            ),
          ),
          const SizedBox(width: 10),
          _BarButton(
            icon: Icons.backspace_outlined,
            tooltip: 'Slet sidste',
            size: height,
            onTap: widget.onBackspace,
          ),
        ],
      ),
    );
  }
}

/// One picture + name inside the sentence field.
class _SentenceWord extends StatelessWidget {
  const _SentenceWord({required this.artefact, required this.barHeight});

  final BoardArtefact artefact;
  final double barHeight;

  @override
  Widget build(BuildContext context) {
    final pictureSize = barHeight - 28;
    final name = artefact.baseArtefact?.name ?? '';

    return Padding(
      padding: const EdgeInsets.symmetric(horizontal: 4),
      child: Column(
        mainAxisAlignment: MainAxisAlignment.center,
        children: [
          SizedBox(
            width: pictureSize,
            height: pictureSize,
            child: ClipRRect(
              borderRadius: BorderRadius.circular(6),
              child: IgnorePointer(child: artefact.content),
            ),
          ),
          const SizedBox(height: 2),
          SizedBox(
            width: pictureSize + 8,
            child: Text(
              name,
              maxLines: 1,
              overflow: TextOverflow.ellipsis,
              textAlign: TextAlign.center,
              style: const TextStyle(fontSize: 11),
            ),
          ),
        ],
      ),
    );
  }
}

class _BarButton extends StatelessWidget {
  const _BarButton({
    required this.icon,
    required this.tooltip,
    required this.size,
    required this.onTap,
  });

  final IconData icon;
  final String tooltip;
  final double size;
  final VoidCallback? onTap;

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: size,
      height: size,
      child: Tooltip(
        message: tooltip,
        child: Material(
          color: _cream,
          elevation: 2,
          borderRadius: BorderRadius.circular(14),
          child: InkWell(
            borderRadius: BorderRadius.circular(14),
            onTap: onTap,
            child: Container(
              decoration: BoxDecoration(
                borderRadius: BorderRadius.circular(14),
                border: Border.all(color: _border),
              ),
              child: Icon(icon, size: 50),
            ),
          ),
        ),
      ),
    );
  }
}
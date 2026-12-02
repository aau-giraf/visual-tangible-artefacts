
import 'package:flutter/cupertino.dart';
import 'package:just_audio/just_audio.dart';
import 'package:http/http.dart' as http;
import 'package:get_it/get_it.dart';
import 'package:vta_app/src/controllers/linear_board_controller.dart';
import 'package:vta_app/src/controllers/talkingmat_controller.dart';
import 'package:vta_app/src/settings/settings_service.dart';
import 'package:vta_app/src/settings/settings_controller.dart';
import 'package:vta_app/src/utilities/api/api_provider.dart';
import 'package:vta_app/src/utilities/audio/artefact_sound_player.dart';
import 'package:vta_app/src/singletons/token.dart';
import 'package:vta_app/src/models/board_model.dart';
import 'package:vta_app/src/ui/widgets/board/board_artifact.dart';
import 'package:vta_app/src/ui/widgets/board/linear_board.dart';
import 'package:vta_app/src/ui/widgets/board/talking_mat.dart';
import 'package:logging/logging.dart';
import 'dart:typed_data';


final _log = Logger('ArtifactBoardController');
typedef VoidCallback = void Function();
typedef MessageCallback = void Function(String message);

class ArtifactBoardController with ArtefactSoundPlayer {
  // Multi-Board Management
  List<Board> availableBoards = [];
  late Board activeBoard;

  bool showDirectional = false;
  TalkingMat? talkingMat;
  LinearBoard? linearBoard;
  late GlobalKey<TalkingMatState> talkingMatKey;
  late GlobalKey<LinearBoardState> linearBoardKey;
  late final TalkingmatController talkingmatController;
  late LinearBoardController linearBoardController;
  int? linearBoardFieldCount;
  final AudioPlayer _audioPlayer = AudioPlayer();
  bool _isPlayingAllSounds = false;

  // Getter for playing state
  bool get isPlayingAllSounds => _isPlayingAllSounds;

  // Callback to notify the view to update UI
  VoidCallback notifyView;
  final SettingsController settingsController;

  // Callback to show messages to the user
  MessageCallback? showMessage;

  /// Update the notifyView callback (useful when widget is recreated)
  void updateNotifyView(VoidCallback newNotifyView) {
    notifyView = newNotifyView;
  }

  /// Update the showMessage callback (useful when widget is recreated)
  void updateShowMessage(MessageCallback? newShowMessage) {
    showMessage = newShowMessage;
  }

  /// Play audio when an artefact is added to the board
  Future<void> _playArtefactAudio(BoardArtefact artifact) async {
    if (artifact.baseArtefact?.soundUrl != null &&
        artifact.baseArtefact!.soundUrl!.isNotEmpty) {
      try {
        await playArtefactSound(artifact.baseArtefact!);
      } catch (e) {
        _log.fine('Error playing artefact audio: $e');
      }
    }
  }

  // Constructor
  ArtifactBoardController(
      {required this.notifyView, required this.settingsController}) {
    // Initialize keys
    talkingMatKey = GlobalKey<TalkingMatState>();
    linearBoardKey = GlobalKey<LinearBoardState>();

    // Initialize controllers
    talkingmatController =
        TalkingmatController(onArtefactAdded: _playArtefactAudio);
    _log.fine(
        '[ArtifactBoardController] Created talkingmatController with ID: ${talkingmatController.hashCode}');

    // Initialize linearBoardController with default field count
    linearBoardFieldCount = 4; // Default value
    linearBoardController = LinearBoardController(
      artifacts: List<BoardArtefact?>.filled(linearBoardFieldCount!, null,
          growable: false),
      fieldCount: linearBoardFieldCount!,
      onArtefactAdded: _playArtefactAudio,
    );

    // Don't create widgets here - they should be created fresh in the build method
    // to avoid duplicate GlobalKey issues. The keys are stored for use in build.
    _log.fine(
        '[ArtifactBoardController] Initialized keys for talkingMat and linearBoard');

    // Initialize configuration (async - will update field count if different)
    _setupLinearBoardController();
    getCurrentBoardStatus();

    // Initialize Multi-Board
    if (availableBoards.isEmpty) {
      final initialBoard = Board(
        title: 'Hovedtavle',
        showDirectional: showDirectional,
        linearBoardFieldCount: linearBoardFieldCount ?? 4,
      );
      availableBoards.add(initialBoard);
      activeBoard = initialBoard;
    }

    // Apply initial setting for text under images (default false)
    talkingmatController
        .setNamesVisibleForAll(settingsController.textUnderImages);
    // Listen for changes to settings and sync name visibility
    settingsController.addListener(_onSettingsChanged);
  }

  void _onSettingsChanged() {
    // When textUnderImages setting changes, update all artefacts on both boards
    // to match the new setting value
    final newNameVisible = settingsController.textUnderImages;

    // Update all artefacts on the TalkingMat
    final talkingMatArtefacts = talkingmatController.value;
    for (var boardArtefact in talkingMatArtefacts) {
      if (boardArtefact.baseArtefact != null) {
        boardArtefact.baseArtefact!.nameShown = newNameVisible;
      }
    }

    // Update all artefacts on the LinearBoard
    final linearArtefacts = linearBoardController.artifacts;
    for (var boardArtefact in linearArtefacts) {
      if (boardArtefact?.baseArtefact != null) {
        boardArtefact!.baseArtefact!.nameShown = newNameVisible;
        _log.info(
            'Debug: _onSettingsChanged - Updated LinearBoard artefact: ${boardArtefact.baseArtefact!.name} to $newNameVisible');
      }
    }

    // Trigger refresh on TalkingMat controller to rebuild all widgets
    talkingmatController.refresh();

    // Sync linear board field count when setting changes
    linearBoardController.setFieldCount(settingsController.linearArtifactCount);

    // Notify view to trigger rebuild and show updated name visibility
    notifyView();
  }

  // --- Multi-Board Methods ---

  void createBoard(String title, {Uint8List? image}) {
    _saveActiveBoardState();

    final newBoard = Board(
      title: title,
      image: image,
      showDirectional: showDirectional,
      linearBoardFieldCount: linearBoardFieldCount ?? 4,
    );

    availableBoards.add(newBoard);
    switchBoard(newBoard.id);
    showMessage?.call('Tavle "$title" er oprettet og aktiveret');
  }

  void deleteBoard(String boardId) {
    if (availableBoards.length <= 1) {
      showMessage?.call('Kan ikke slette den sidste tavle');
      return; // Prevent deleting last board
    }

    final boardToDelete = availableBoards.firstWhere((b) => b.id == boardId);

    // If deleting active board, switch first
    if (activeBoard.id == boardId) {
      final otherBoard = availableBoards.firstWhere((b) => b.id != boardId);
      switchBoard(otherBoard.id);
    }

    availableBoards.removeWhere((b) => b.id == boardId);
    showMessage?.call('Tavle "${boardToDelete.title}" er slettet');
    notifyView();
  }

  void switchBoard(String boardId) {
    if (activeBoard.id == boardId) return;

    final newBoard = availableBoards.firstWhere((b) => b.id == boardId,
        orElse: () => activeBoard);

    if (newBoard != activeBoard) {
      _saveActiveBoardState();
      _switchToBoard(newBoard);
    }
  }

  void _switchToBoard(Board board) {
    activeBoard = board;
    _loadBoardState(board);
    showMessage?.call('Skiftet til tavle "${board.title}"');
    notifyView();
  }

  void _saveActiveBoardState() {
    activeBoard.talkingMatArtifacts = List.from(talkingmatController.value);
    activeBoard.linearBoardArtifacts =
        List.from(linearBoardController.artifacts);
    activeBoard.showDirectional = showDirectional;
    activeBoard.linearBoardFieldCount = linearBoardFieldCount ?? 4;
  }

  void _loadBoardState(Board board) {
    // Update view mode
    if (showDirectional != board.showDirectional) {
      showDirectional = board.showDirectional;
      SettingsService().updateShowDirectionalBoard(showDirectional);
    }

    // Update Linear Board Field Count
    if (board.linearBoardFieldCount != linearBoardFieldCount) {
      linearBoardFieldCount = board.linearBoardFieldCount;
      linearBoardController.setFieldCount(linearBoardFieldCount!);
    }

    // Update Linear Board Artifacts
    // Create a list of correct size
    List<BoardArtefact?> newLinearArtifacts =
        List.filled(linearBoardFieldCount!, null);
    for (int i = 0; i < newLinearArtifacts.length; i++) {
      if (i < board.linearBoardArtifacts.length) {
        newLinearArtifacts[i] = board.linearBoardArtifacts[i];
      }
    }

    // Restore the controller's artifacts.
    linearBoardController.restoreArtifacts(newLinearArtifacts);

    // Update Talking Mat
    talkingmatController.value = List.from(board.talkingMatArtifacts);
  }

  /// Function for setting up the linear board
  void _setupLinearBoardController() async {
    // Get the count of fields from settings
    int? count = await SettingsService().linearArtifactCount() ?? 4;
    // If count is not current count, update controller
    if (count != linearBoardFieldCount) {
      linearBoardFieldCount = count;
      // Update the controller with new field count, resizing the artifacts list
      linearBoardController.setFieldCount(linearBoardFieldCount!);
      notifyView();
    }
  }

  /// Get the current status of whether the board is at talking mat or directional
  void getCurrentBoardStatus() async {
    // Get status from settings
    bool? showDirectionalBoard = await SettingsService().showDirectionalBoard();
    // If the bool is not null or not equal to current, update status
    if (showDirectionalBoard != null &&
        showDirectionalBoard != showDirectional) {
      showDirectional = showDirectionalBoard;
      notifyView();
    }
  }

  /// Switch the status of whether the board is at talking mat or directional
  void switchCurrentBoard() async {
    bool newStatus = !showDirectional;
    // Update the setting with SettingsService
    await SettingsService().updateShowDirectionalBoard(newStatus);
    showDirectional = newStatus;
    notifyView();
  }

  /// Add an artifact to the currently active board
  void addArtifactToCurrentBoard(BoardArtefact artifact) {
    // Note: artifact.nameVisible now reads from baseArtefact.nameShown
    // New artefacts will already have the correct nameShown value from the backend
    if (showDirectional) {
      linearBoardController.addArtifact(artifact);
    } else {
      talkingmatController.addArtifact(artifact);
    }
    notifyView();
  }
    /// Add a picture to a specific board (switches to that board first)
  void addArtifactToBoard(String boardId, BoardArtefact artifact) {
    switchBoard(boardId);
    addArtifactToCurrentBoard(artifact);
  }

  /// Play all artefact sounds on the current board sequentially
  Future<void> playAllArtefactSounds() async {
    if (_isPlayingAllSounds) {
      // If already playing, stop the current playback
      await _audioPlayer.stop();
      _isPlayingAllSounds = false;
      notifyView();
      return;
    }

    _isPlayingAllSounds = true;
    notifyView();

    try {
      List<BoardArtefact> artefacts;

      // Get artefacts from the current board
      if (showDirectional) {
        // Linear board
        _log.fine(
            'Debug: ArtifactBoardController - Total artefacts on linear board: ${linearBoardController.artifacts.length}');

        // Debug each artefact
        for (var artifact in linearBoardController.artifacts) {
          if (artifact != null) {
            _log.fine(
                'Debug: ArtifactBoardController - Linear Artefact ID: ${artifact.baseArtefact?.artefactId}, soundUrl: ${artifact.baseArtefact?.soundUrl}');
          }
        }

        artefacts = linearBoardController.artifacts
            .where((artifact) =>
                artifact?.baseArtefact?.soundUrl?.isNotEmpty == true)
            .cast<BoardArtefact>()
            .toList();
      } else {
        // Talking mat
        _log.fine(
            'Debug: ArtifactBoardController - Total artefacts on talking mat: ${talkingmatController.value.length}');

        // Debug each artefact
        for (var artifact in talkingmatController.value) {
          _log.fine(
              'Debug: ArtifactBoardController - TalkingMat Artefact ID: ${artifact.baseArtefact?.artefactId}, soundUrl: ${artifact.baseArtefact?.soundUrl}');
        }

        artefacts = talkingmatController.value
            .where((artifact) =>
                artifact.baseArtefact?.soundUrl?.isNotEmpty == true)
            .toList();
      }

      if (artefacts.isEmpty) {
        _log.fine(
            'Debug: ArtifactBoardController - No artefacts with sound found on the board');
        _isPlayingAllSounds = false;
        notifyView();
        return;
      }

      _log.fine(
          'Debug: ArtifactBoardController - Playing ${artefacts.length} artefact sounds sequentially');

      for (var boardArtefact in artefacts) {
        if (_isPlayingAllSounds) {
          try {
            final token = GetIt.instance.get<Token>().value;
            final apiProvider = GetIt.instance.get<ApiProvider>();

            if (token != null) {
              final audioUrl =
                  '${apiProvider.baseUrl}Artefacts/${boardArtefact.baseArtefact!.artefactId}/play-audio';
              _log.fine(
                  'Debug: ArtifactBoardController - Playing sound for artefact ${boardArtefact.baseArtefact!.artefactId}');

              // Fetch the audio data
              final response = await http.get(
                Uri.parse(audioUrl),
                headers: {
                  'Authorization': 'Bearer $token',
                },
              );

              if (response.statusCode == 200) {
                // Set and play the audio
                await _audioPlayer.setAudioSource(
                  AudioSource.uri(Uri.dataFromBytes(response.bodyBytes,
                      mimeType: 'audio/mpeg')),
                );

                await _audioPlayer.play();

                // Wait for the audio to complete before playing the next one
                await _audioPlayer.playerStateStream.firstWhere((state) =>
                    state.processingState == ProcessingState.completed);

                _log.fine(
                    'Debug: ArtifactBoardController - Finished playing sound for artefact ${boardArtefact.baseArtefact!.artefactId}');
              }
            }
          } catch (e) {
            _log.fine(
                'Debug: ArtifactBoardController - Error playing sound for artefact ${boardArtefact.baseArtefact?.artefactId}: $e');
            // Continue to next artefact even if this one fails
          }
        }
      }
    } finally {
      _isPlayingAllSounds = false;
      notifyView();
    }

    // finished playing all artefact sounds
  }

  /// Dispose of resources
  void dispose() {
    try {
      settingsController.removeListener(_onSettingsChanged);
    } catch (e) { _log.fine('Error removing settings listener: $e'); }
    _audioPlayer.dispose();
  }
}

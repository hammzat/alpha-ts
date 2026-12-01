using EFT;
using UnityEngine;

public class EFTHardSettings : ScriptableObject
{
	private static EFTHardSettings _E000;

	public SoundBank KillSoundBank;

	public AnimationCurve TinnitusSound;

	public AnimationCurve TinnitusLowpas;

	public AnimationCurve MainChannelLevel;

	public float MAXIMUM_BODYPART_VELOCITY = 5f;

	public bool QuickFBBIK;

	public float HIT_FORCE = 20f;

	public AnimationCurve JumpEndLevelCurve;

	public AnimationCurve JumpEndSpeedCurve;

	public bool STICKY_HANDS;

	public float PICKUP_DELAY = 1f;

	public AnimationCurve CURVA;

	public float LOOT_RAYCAST_DISTANCE = 1f;

	public float CULL_RECOIL = 10f;

	public float CULL_GROUNDER = 40f;

	public float SNATCHER_LIMP_WEIGHT = 0.0133f;

	public float DoubleClickTime = 0.2f;

	[Header("Player.AudioController")]
	public AnimationCurve SoundRolloff;

	public AnimationCurve SpreadCurve;

	public float SPRINT_SOUND_DELAY = 0.05f;

	public float TURN_SOUND_DELAY = 0.5f;

	public float TURN_ANGLE = 55f;

	public float FAST_TURN_ANGLE = 70f;

	public float GEAR_SOUND_DELAY = 0.2f;

	public float GEAR_FAST_DELAY = 0.2f;

	[Header("Weapon")]
	public float STOP_AIMING_AT;

	public double IDLING_MAX_TIME = 300.0;

	public float OVERLAP_CAST_RADIUS;

	public bool FORCE_JAM;

	public bool FORCE_MISFIRE;

	public LayerMask WEAPON_OCCLUSION_LAYERS;

	[Header("Shell Shot Extraction")]
	public Vector2 SHELLS_EXCTRACT_FORCE_X_RANGE = new Vector2(1f, 2f);

	public Vector2 SHELLS_EXCTRACT_FORCE_Y_RANGE = new Vector2(0.1f, 0.72f);

	public Vector2 SHELLS_EXCTRACT_FORCE_Z_RANGE = new Vector2(-0.2f, 0.2f);

	public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_X = new Vector2(2f, 5f);

	public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_Y = new Vector2(2f, 5f);

	public Vector2 SHELLS_EXCTRACT_ROTATION_RANGE_Z = new Vector2(2f, 5f);

	public float SHELL_FORCE_MULTIPLIER = 1f;

	[Header("Shell MISFIRE Extraction")]
	public Vector2 SHELLS_MISFIRE_FORCE_X_RANGE = new Vector2(1f, 2f);

	public Vector2 SHELLS_MISFIRE_FORCE_Y_RANGE = new Vector2(0.1f, 0.72f);

	public Vector2 SHELLS_MISFIRE_FORCE_Z_RANGE = new Vector2(-0.2f, 0.2f);

	public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_X = new Vector2(2f, 5f);

	public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_Y = new Vector2(2f, 5f);

	public Vector2 SHELLS_MISFIRE_ROTATION_RANGE_Z = new Vector2(2f, 5f);

	[Header("Shell JAM Extraction")]
	public Vector2 SHELLS_JAM_FORCE_X_RANGE = new Vector2(1f, 2f);

	public Vector2 SHELLS_JAM_FORCE_Y_RANGE = new Vector2(0.1f, 0.72f);

	public Vector2 SHELLS_JAM_FORCE_Z_RANGE = new Vector2(-0.2f, 0.2f);

	public Vector2 SHELLS_JAM_ROTATION_RANGE_X = new Vector2(2f, 5f);

	public Vector2 SHELLS_JAM_ROTATION_RANGE_Y = new Vector2(2f, 5f);

	public Vector2 SHELLS_JAM_ROTATION_RANGE_Z = new Vector2(2f, 5f);

	[Header("Grenade")]
	public float GrenadeForce = 20f;

	public ForceMode GrenadeForceMode = ForceMode.Impulse;

	[Header("Visual Effects")]
	public bool PLAYER_HIT_DECALS_ENEBLED = true;

	public bool HIT_EFFECTS_ENABLED = true;

	public bool HEAT_EMITTER_ENABLED = true;

	public bool SHOT_EFFECTS_ENABLED = true;

	public bool DEFERRED_DECALS_ENABLED = true;

	public bool EDITOR_DEFERRED_DECALS_ENABLED = true;

	[Header("Player")]
	public EPlayerState[] NO_AIM_STATES;

	public float DELTA_SPEED = 0.05f;

	public float PLAYER_MOVEMENT_HEIGHT_DAMPER = 10f;

	public float PLAYER_HEIGHT_DAMPER = 20f;

	public float DELTA_LEVEL = 0.1f;

	public float DIRECTION_LERP_SPEED = 10f;

	public float HANDS_TO_BODY_MAX_ANGLE = 55f;

	public int MAX_FRAMES_WITHOUT_INPUT = 10;

	public float POSE_CHANGING_SPEED = 3f;

	public float TILT_CHANGING_SPEED = 10f;

	public float CHARACTER_SPEED_CHANGING_SPEED = 3f;

	public float TRANSFORM_ROTATION_LERP_SPEED = 50f;

	public float[] ANIMATION_BLEND_ERRORS;

	public AnimationCurve DIRECTION_CURVE;

	public AnimationCurve PRONE_DIRECTION_CURVE;

	public AnimationCurve LIFT_VELOCITY_BY_SPEED;

	public AnimationCurve JUMP_DELAY_BY_SPEED;

	public float LANDING_PREDICTION = 1f;

	public float AIR_MIN_SPEED;

	public float AIR_LERP;

	public LayerMask MOVEMENT_MASK;

	public LayerMask GROUNDING_MASK;

	public LayerMask KICK_LAYER_MASK;

	public AnimationCurve LOOKAT_SPEED;

	public float PRONE_TRUNK_ROTATION_LIMIT = 15f;

	[Header("Ballistic")]
	public BallisticPreset[] ColliderPresets;

	public float DECAL_SHIFT = 0.1f;

	public float AIM_PROCEDURAL_INTENSITY = 0.75f;

	public float PROCEDURAL_INTENSITY_AT_ZERO_LEVEL_POSE = 0.75f;

	public float PRONE_SNAP_TIME = 2f;

	public float SOUND_SHIFT_WALK = 0.1f;

	[Header("BallisticEffects")]
	public float DRAW_BLOOD_ON_WALLS_MAX_DISTANCE = 5f;

	public LayerMask ENVIRONMENT_HIT_MASK = -1;

	public bool DRAW_DEFERRED_DECALS = true;

	[Header("Network")]
	public int MAX_PACKET_QUEUE = 10;

	public float MAX_POSITION_ERROR = 1f;

	public float LOCAL_PLAYER_PREDICTION_THRESHOLD = 0.05f;

	[Range(0f, 1f)]
	public float IDLE_CORRECTION_MULTIPLIER = 0.0001f;

	[Range(0f, 1f)]
	public float MOVE_CORRECTION_MULTIPLIER = 0.78f;

	[Header("---------- RUN")]
	[Range(0f, 1f)]
	[Header("------ Debug network smoothing params ---------")]
	public float TMP_RUN_ROTATION_DUMPER = 0.5f;

	[Range(0f, 1f)]
	public float TMP_RUN_MOVE_DUMPER = 0.95f;

	[Header("---------- SPRINT")]
	[Range(0f, 1f)]
	public float TMP_SPRINT_ROTATION_DUMPER = 0.5f;

	[Range(0f, 1f)]
	public float TMP_SPRINT_MOVE_DUMPER = 0.95f;

	[Header("---------- IDLE")]
	[Range(0f, 1f)]
	public float TMP_IDLE_ROTATION_DUMPER = 0.1f;

	[Range(0f, 1f)]
	public float TMP_IDLE_MOVE_DUMPER = 0.09f;

	[Range(0f, 1f)]
	[Header("---------- JUMP")]
	public float TMP_JUMP_MOVE_DUMPER = 0.1f;

	[Range(0f, 1f)]
	public float TMP_JUMP_ROTATION_DUMPER = 0.05f;

	[Header("-------- Warp params")]
	public float WARP_MOVE_STATE_DISTANCE = 1.5f;

	public float WARP_IDLE_STATE_DISTANCE = 1.5f;

	[Header("Icons")]
	public StaticIcons StaticIcons;

	public Quaternion[] LEFT_HAND_QTS;

	public Quaternion[] RIGHT_HAND_QTS;

	public static EFTHardSettings Instance => _E000 ?? (_E000 = Resources.Load<EFTHardSettings>(_E914._E000(20977)));
}

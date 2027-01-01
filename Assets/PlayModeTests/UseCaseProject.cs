using UnityEngine;

namespace Test2D.PlayModeTests
{
    /// <summary>
    /// What differs between the two projects' use cases: the game's installer and actions, the variables their scripts
    /// store into, the characters they name, how their Item menus list key items, and which way is up.
    /// </summary>
    internal static class UseCaseProject
    {
        internal const string GAME_INSTALLER = "Assets/Test2D Global Installer.asset";
        internal const string ACTIONS        = "Assets/Samples/RPG Framework Starter/0.1.0/Starter/Starter Input Actions.inputactions";
        internal const string CONFIRM        = "Player/Confirm";
        internal const string BATTLE_CANCEL  = "Player/Cancel";
        internal const string MENU_DELETE    = "UI/Delete";
        internal const string BATTLE_RESULT  = "UseCaseBattleResult";
        internal const string COUNTDOWN_LEFT = "UseCaseCountdownLeft";
        internal const string ANSWER         = "UseCaseAnswer";
        internal const string MUSIC_PLAYING  = "UseCaseMusicPlaying";
        internal const string GAME_OVER_FIELD = "GameOver";
        internal const string SAMPLE_FIELD    = "SampleField";
        internal const string STAND_X         = "UseCaseStandX";
        internal const string STAND_Y         = "UseCaseStandY";
        internal const string STAND_Z         = "UseCaseStandZ";
        internal const string STAND_DIRECTION = "UseCaseStandDirection";
        internal const string IN_RANGE        = "UseCaseInRange";
        internal const string PARTY_SLOT         = "UseCasePartySlot";
        internal const string CHARACTER_JOINED   = "UseCaseCharacterJoined";
        internal const string FIRST_CHARACTER    = "Knight";
        internal const string SECOND_CHARACTER   = "Mage";
        internal const string THIRD_CHARACTER    = "Ranger";
        internal const string UNJOINED_CHARACTER = "Ranger";
        internal const string ITEM_COUNT         = "UseCaseItemCount";

        // Where UseCaseStatuses keeps whether the leader is poisoned.
        internal const string HAS_STATUS = "UseCaseHasStatus";

        // UseCaseCodex's entry, its category, the element of the category's array it keeps its state in, and where the
        // script reads it.
        internal const string CODEX_ENTRY    = "Arrival";
        internal const string CODEX_CATEGORY = "Journal";
        internal const string CODEX_ARRAY    = "CodexJournal";
        internal const int    CODEX_ELEMENT  = 0;
        internal const string CODEX_STATE    = "UseCaseCodexState";

        // The bestiary, its array, and the element and row of Slime, every enemy of the Slimes the battle use cases fight:
        // the first entry, listed first, as the bestiary lists every place.
        internal const string BESTIARY       = "Bestiary";
        internal const string BESTIARY_ARRAY = "CodexBestiary";
        internal const int    SLIME_ELEMENT  = 0;
        internal const int    SLIME_ROW      = 0;

        // UseCaseItemUse's member out of the party: the unjoined character, roster record 2, joined after the second
        // character and shown third among the Item menu's members.
        internal const int RESERVE_RECORD = 2;
        internal const int RESERVE_PLACE  = 2;

        // UseCasePartySelect's member left out of the party, first in the reserve, and where UseCaseCharacterLocked's locked
        // character, the second, is in party select: out of the party, first in the reserve.
        internal const string RESERVE_CHARACTER = "Ranger";
        internal const bool   LOCKED_IN_RESERVE = true;
        internal const int    LOCKED_PLACE      = 0;

        // Which way an entity faces, as GET_ENTITY_DIRECTION reads it: a 2D turn is anticlockwise from up the screen.
        internal const float FACING_RIGHT  = -90f;
        internal const float MARKER_FACING = 180f;

        internal static Vector3 Up => Vector3.forward;

        // The way an unturned spawn point faces the player.
        internal static Vector3 Ahead => Vector3.up;

        // Whether the Item menu lists key items apart, under an entry of their own after Sort.
        internal static bool KeyItemsApart => false;

        // Whether UseCaseNameEntry names a pet before the first character.
        internal static bool NamesAPet => false;

        // Where UseCaseScrollToPoint scrolls the view.
        internal static Vector3 ScrollPoint => new Vector3(-7.4f, 6.5f, 0f);
    }
}

using ActionMenu;
using MelonLoader;
using System.Linq;
using ABI_RC.Core.InteractionSystem;
using ABI_RC.Core.EventSystem;
using ABI_RC.Core.Player;

[assembly:MelonGame(null, "ChilloutVR")]
[assembly:MelonInfo(typeof(ActionMenuAvatarsList.ActionMenuAvatarsListMod), "ActionMenuAvatarsList", "1.0.0", "daky", "https://github.com/dakyneko/DakyModsCVR")]
[assembly: MelonAdditionalDependencies("ActionMenu")]

namespace ActionMenuAvatarsList
{
    public class ActionMenuAvatarsListMod : MelonMod
    {

        private Menu lib;
        public override void OnInitializeMelon() => lib = new Menu();

        public class Menu : ActionMenu.ActionMenuMod.Lib
        {
            protected override string modName => "Avatars List";

            // TODO: sort by most recent first + bonus if persistent on disk
            // TODO: cut at last 5 most used/recent and add a paginated More pages

            override protected void OnGlobalMenuLoaded(Menus menus)
            {
                ModsMainMenu(menus).Add(new MenuItem()
                {
                    name = modName,
                    icon = "../CVRTest/gfx/nav-avatars.svg",
                    // TODO: need fetch pages (here only first cached page)
                    action = BuildCallbackMenu("avatars", () => ViewManager.Instance._avatarsPaged.Select(avatar => new MenuItem()
                    {
                        name = avatar.AvatarName,
                        icon = avatar.AvatarImageUrl,
                        action = BuildButtonItem("avatar_" + avatar.AvatarName, () =>
                        {
                            ActionMenuMod.Toggle(false);
                            AssetManagement.Instance.LoadLocalAvatar(avatar.AvatarId);
                        }),
                    }).ToList()),
                });

                ModsMainMenu(menus).Add(new MenuItem()
                {
                    name = "Props list", // TODO: separate mod?
                    icon = "../CVRTest/gfx/btn-props.svg",
                    // TODO: need fetch pages (here only first cached page)
                    action = BuildCallbackMenu("props", () => ViewManager.Instance._spawnablesPaged
                        .Where(s => s.SpawnableId != "" && s.SpawnableName != "")
                        .Select(s => new MenuItem()
                    {
                        name = s.SpawnableName,
                        icon = s.SpawnableImageUrl,
                        action = BuildButtonItem("spawnable_" + s.SpawnableName, () =>
                        {
                            // TODO: should add "wait recenter then close"
                            //ActionMenuMod.Toggle(false);
                            PlayerSetup.Instance.DropProp(s.SpawnableId);
                        }),
                    }).ToList()),
                });
            }
        }
    }
}

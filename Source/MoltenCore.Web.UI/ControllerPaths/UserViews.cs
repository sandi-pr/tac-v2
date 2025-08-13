using MoltenCore.Attributes;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL;
using MoltenCore.Logic;
using MoltenCore.Web.UI.Components.Core;
using MoltenCore.Web.UI.Components.RefData;
using MoltenCore.Web.UI.Components.User;
using MoltenCore.Web.UI.ViewContext;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Web.UI.ControllerPaths
{
    public class UserViews : ControllerPathContainer
    {
        public override void Init()
        {
            var calendar = new BlazorControllerPath("User", "Calendar", typeof(CalendarViewComponent));
            var directory = new BlazorControllerPath("User", "Directory", typeof(DirectoryComponent));
            var chat = new BlazorControllerPath("User", "Messaging", typeof(MessagingComponent));
            var tasks = new BlazorControllerPath("User", "Tasks", typeof(TasksComponent));
            var notifications = new BlazorControllerPath("User", "Notifications", typeof(NotificationsComponent));
            //var profile = new BlazorControllerViewModel("User", "Profile", typeof(ProfileComponent));
            //var home = new DetailsControllerPath("User", "Home", (session, component) =>
            //{
            //    var view = component as DetailsViewComponent;
            //  var ret = new DetailsViewContext();
            //  var user = session.CurrentUser;

            //  ret.Title = "Home";
            //  ret.Model = user;
            //  /*
            //  ret.Tabs.Add(new DetailsViewTab("Analytics", WebIcon.Duotone.Tachometer, (component) =>
            //  {
            //      var ret = new DashboardTabPanel(new UIFactory().Dashboard(user, session));
            //      return ret;
            //  }));*/
            //  foreach (var tab in CoreUI.UserViews.HomeTabs)
            //  {
            //      if (tab.ShouldShow(session))
            //      {
            //          ret.Tabs.Add(tab.Tab);
            //      }
            //  }

            //  return ret;
            //});

            var help = new BlazorControllerPath("support", "documentation", typeof(DocumentationViewComponent));

            var profile2 = new DetailsControllerPath("User", "Profile", (session, component) =>
            {
                var view = component as DetailsViewComponent;
                var ret = new DetailsViewContext();
                var user = session.CurrentUser;
                if(component.ControllerViewId != null)
                {
                    user = session.GetUserFromId(component.ControllerViewId);
                }
                ret.Title = user.DisplayName;
                ret.HeaderMode = DetailsViewContext.HeaderModes.CustomComponent;
                ret.CustomerHeaderComponentType = typeof(ProfileHeaderComponent);
                ret.Model = user;

                ret.Tabs.Add(new DetailsViewTab("Feed", WebIcon.Duotone.Newspaper, (component) =>
                {
                    return new DetailsBlazorTabView(typeof(ProfileFeedComponent), new List<KeyValuePair<string, object>>() { new KeyValuePair<string, object>("UserId", user.Id) });
                }));

                foreach (var tab in CoreUI.UserViews.ProfileTabs)
                {
                    if (tab.ShouldShow(session))
                    {
                        ret.Tabs.Add(tab.Tab);
                    }
                }

                return ret;
            });

            var settings = new DetailsControllerPath("User", "Settings", (session, component) =>
            {

                var view = component as DetailsViewComponent;
                var ret = new DetailsViewContext();
                var user = session.CurrentUser;
                ret.Title = user.DisplayName;

                ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.Newspaper, (component) =>
                {
                    var info = new UIFactory().Info(user, session);
                    var ret = new InfoViewViewTabPanel(info);
                    return ret;
                }));

                ret.Tabs.Add(new DetailsViewTab("Edit", WebIcon.Duotone.pencil, (component) =>
                {
                    var ret = new PocoDetailsViewTabFormPanel(user, user.Logic().EditMeFormFields(session,user), delegate
                    {
                        session.SaveChanges();
                    });
                    return ret;
                }));
                /*
                ret.Tabs.Add(new DetailsViewTab("Preferences", WebIcon.Duotone.HorizontalSliders, (com) =>
                {
                    var dic = new Dictionary<string, object>();
                    dic.Add("Level", PreferenceLevel.User);
                    dic.Add("ContextMode", EntityManagerComponent.DisplayContext.UserSettings);
                    return new DetailsBlazorTabView(typeof(EntityManagerComponent), dic.ToList());
                }));*/
                ret.ActionProvider = (details) => 
                {
                    return new List<CoreLogic.TypeActions.EntityInstanceAction>()
                    {
                        new CoreLogic.TypeActions.EntityInstanceAction("Change Password",WebIcon.Duotone.key,async (ui,model )=>
                        {
                            return await ChangePassword(user, ui);
                        }),
                        new CoreLogic.TypeActions.EntityInstanceAction("Change Avatar",WebIcon.Duotone.PolaroidImage,async (ui,model )=>
                        {
                            var image = await ui.RequestImage("New Avatar", null);
                            if(image.Confirmed)
                            {
                                var user = ui.Session.CurrentUser;
                                var tmp = System.IO.Path.GetTempFileName();
                                System.IO.File.WriteAllBytes(tmp, image.ImagesAsBytes());
                                image.ImageBase64 = null;
                                if(user.UploadedImage == null){user.UploadedImage = new Data.SQL.Entities.Owned.UploadedImage(); }
                                user.UploadedImage.WriteFile(tmp, image.Filename, ui.Session.WebUploadPath, typeof(DBUser).GetProperty("UploadedImage"));
                                System.IO.File.Delete(tmp);
                                user.Avatar = ui.Session.ConvertToWebPath(user.UploadedImage.FilePath);
                                ui.Session.Data.PushChanges();
                            }
                            return new EntityActionResult(true);
                        }),
                        new CoreLogic.TypeActions.EntityInstanceAction("Authenticator Settings",WebIcon.Duotone.KeySkeleton,async (ui,model )=>
                        {
                            await ui.TwoFactorSettings();
                            return new EntityActionResult(true);
                        }),
                        new CoreLogic.TypeActions.EntityInstanceAction("Change Cover",WebIcon.Duotone.PaintRoller,async (ui,model )=>
                        {
                            var dic = new Dictionary<string, string>();
                            var options = Enum.GetValues(typeof(MoltenCore.Constants.Enums.ProfileCovers));
                            foreach (var option in options)
                            {
                                dic.Add(option.ToString(), option.ToString());
                            }
                             var result = await ui.SelectionSheet("Change Cover", dic.ToList().Select(s => new ListItem(s.Key, s.Value)).ToList());
                            if (result.Confirmed)
                            {
                                var selected = result.Item;
                                ui.Session.CurrentUser.CoverStyle = (MoltenCore.Constants.Enums.ProfileCovers)Enum.Parse(typeof(MoltenCore.Constants.Enums.ProfileCovers), selected.Value.ToString());
                                ui.Session.Data.PushChanges();
                            }
                            return new EntityActionResult(true);
                        })
                    };
                };


            foreach (var tab in CoreUI.UserViews.SettingsTabs)
                {
                    if (tab.ShouldShow(session))
                    {
                        ret.Tabs.Add(tab.Tab);
                    }
                }

                return ret;
            });
        }

        public async Task<EntityActionResult> ChangePassword(DBUser user, IUserInteraction ui)
        {
            var modal = new InputDialogueModel("Change Password", "Please enter your new password below.", "Set Password");
            modal.Size = Constants.Enums.SizeType.Small;
            modal.Inputs.Add(new InputDialogueModel.Input("New Password", InputDialogueInputType.Password));
            modal.Inputs.Add(new InputDialogueModel.Input("Repeat Password", InputDialogueInputType.Password));
            var password = await ui.InputDialogue(modal);
            if (password.Confirmed)
            {
                var newPass = password.GetValue<string>(0);
                var newPassConfirm = password.GetValue<string>(1);
                if (newPass == newPassConfirm)
                {
                    var logic = new UserLogic();
                    var token = await ui.Session.UserManager.GeneratePasswordResetTokenAsync(user);
                    var changed = await ui.Session.UserManager.ResetPasswordAsync(user, token, newPass);
                    if(changed.Succeeded)
                    {
                        await ui.Alert("Success!","Your password has been changed.");
                    }
                    else
                    {
                        await ui.Error("Error", "Error setting password. "+String.Join(" ", changed.Errors.Select(s => s.Description).ToList()));
                        return await ChangePassword(user, ui);
                    }
                }
                else
                {
                    await ui.Error("Error", "Your password reset has failed, both passwords need to be the same.");
                    return await ChangePassword(user, ui);
                }
            }
            return new EntityActionResult(true);
        }
    }
}

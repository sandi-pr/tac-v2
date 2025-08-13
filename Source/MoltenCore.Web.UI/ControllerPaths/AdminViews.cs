using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Data;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.DataPortability;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Mobile;
using MoltenCore.Data.DTO.Mobile.UI;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities.Dynamic;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Logic;
using MoltenCore.Utility;
using MoltenCore.Web.UI.Components.Admin;
using MoltenCore.Web.UI.Components.Core;
using MoltenCore.Web.UI.Components.RefData;
using MoltenCore.Web.UI.ViewContext;
using MoltenCore.Web.UI.ViewModels;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using static MoltenCore.Logic.CoreLogic.ScheduledTasks;
using static System.Net.Mime.MediaTypeNames;

namespace MoltenCore.Web.UI.ControllerPaths
{
    public class AdminViews : ControllerPathContainer
    {
        public DateTime NextRun { get; private set; }

        public override void Init()
        {
            CoreUI.ControllerPaths.RegisterView(new MoltenCore.Web.UI.ControllerPaths.DetailsControllerPath("admin", "backups", (controller, session) => {
                var ret = new DetailsViewContext();
                var model = new BackupsViewModel(session.Session.WWWPath);
                ret.Title = model.Title;
                ret.Model = model;
                ret.Tabs.Add(new DetailsViewTab("Backups", WebIcon.Duotone.Server, (com) =>
                {
                    model.Refresh();
                    return new DetailsViewTabListPanel("Created,Size,Files", model.Backups.AsQueryable(), null, typeof(BackupsViewModel.BackupViewModel));
                }));

                return ret;
            }));

            CoreUI.Navigation.RegisterNavItem("Backups", WebIcon.Duotone.HDD, "/core/view/admin/backups", CoreUI.Navigation.Location.Admin, Constants.PermissionNames.SuperAdmin);

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(BackupsViewModel.BackupViewModel), new CoreLogic.TypeActions.EntityInstanceAction("Download", WebIcon.Duotone.Download, async (ui, model) =>
            {
                var backup = model as BackupsViewModel.BackupViewModel;
                await ui.DownloadFile("Backup_" + backup.Created.ToString("yyyy-MM-dd-HH-mm-ss") + ".corebackup", System.IO.File.ReadAllBytes(backup.Path));
                return new EntityActionResult();
            }), "Allows the current user to download the selected backup.");

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(BackupsViewModel.BackupViewModel), new CoreLogic.TypeActions.EntityInstanceAction("Remove", WebIcon.Duotone.Trash, async (ui, model) =>
            {
                var backup = model as BackupsViewModel.BackupViewModel;
                var confirm = await ui.IconDialogue("Delete Backup?", "Are you sure you want to delete this backup? this action cannot be undone.", WebIcon.Duotone.ExclamationTriangle, "Delete", "Cancel", Constants.Enums.ColorType.Danger);
                if (confirm.Confirmed)
                {
                    System.IO.File.Delete(backup.Path);
                    return new EntityActionResult(true);
                }
                return new EntityActionResult();
            }), "Allows the current user to download the selected backup.");

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(BackupsViewModel.BackupViewModel), new CoreLogic.TypeActions.EntityInstanceAction("Restore", WebIcon.Duotone.HDD, async (ui, model) =>
            {
                var context = new DataPortabilityContext(ui.Session.WWWPath);
                try
                {
                    var file = model as BackupsViewModel.BackupViewModel;
                    Task.Run(async delegate {
                        await context.Restore(ui.Session, file.Path, true);
                    });
                    await Task.Delay(500);
                    while (context.Busy)
                    {
                        await ui.ShowLoading(context.Status);
                        await Task.Delay(5);
                    }
                    await ui.ShowLoading();
                    await ui.HideLoading();
                }
                catch
                {
                    await ui.HideLoading();
                    await ui.IconAlert("Error", context.Status, WebIcon.Duotone.ExclamationSquare, "Ok");
                }
                return new EntityActionResult(true);
            }), "Allows the current user to download the selected backup.");

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(BackupsViewModel), new CoreLogic.TypeActions.EntityInstanceAction("Generate Backup", WebIcon.Duotone.Save, async (ui, model) =>
            {
                await ui.ShowLoading();
                var context = new DataPortabilityContext(ui.Session.WWWPath);
                try
                {
                    
                    Task.Run(async delegate {
                        await context.Backup(ui.Session, true, true);
                    });
                    await Task.Delay(500);
                    while(context.Busy)
                    {
                        await ui.ShowLoading(context.Status);
                        await Task.Delay(5);
                    }
                    await ui.HideLoading();
                    await ui.IconAlert("Success", context.Status, WebIcon.Duotone.CheckCircle, "Ok");
                }
                catch
                {
                    await ui.HideLoading();
                    await ui.IconAlert("Error", context.Status, WebIcon.Duotone.ExclamationSquare, "Ok");
                }
                return new EntityActionResult(true);
            }), "Allows the current user to backup the entire system to an archive file.");

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(BackupsViewModel), new CoreLogic.TypeActions.EntityInstanceAction("Restore Backup", WebIcon.Duotone.HDD, async (ui, model) =>
            {
                var context = new DataPortabilityContext(ui.Session.WWWPath);
                try
                {
                    var file = await ui.FileUpload("Restore Backup", "Upload a backup package to begin the data restore process.", ".corebackup,.zip");
                    if(file.Confirmed && file.File != null)
                    {
                        var path = System.IO.Path.GetTempFileName();
                        System.IO.File.WriteAllBytes(path, file.File);
                        Task.Run(async delegate {
                            await context.Restore(ui.Session, path, true);
                        });
                        await Task.Delay(500);
                        while (context.Busy)
                        {
                            await ui.ShowLoading(context.Status);
                            await Task.Delay(5);
                        }
                        await ui.ShowLoading();
                        //await context.Restore(ui.Session, true, true);
                    }
                    await ui.HideLoading();
                }
                catch
                {
                    await ui.HideLoading();
                    await ui.IconAlert("Error", context.Status, WebIcon.Duotone.ExclamationSquare, "Ok");
                }
                return new EntityActionResult(true);
            }), "Allows the current user to upload and restore backup data.");



            var themes = new ListingControllerPath("Admin", "Themes", (session, com) =>
            {
                var data = CoreData.Themes.Current().Select(s => new
                {
                    Name = s.Name.AddSpaces(),
                    Active = Settings.Current().UI.Theme == s.Id,
                    Url = "/core/view/admin/theme/" + s.Id
                }).ToList().AsQueryable();
                return new ListingViewContext2("Name,Active", "",null, data, data.First().GetType(), session, null);
            }, "admin")
            { Icon = WebIcon.Duotone.PaintRoller, EnableMenu = true };

            var theme = new DetailsControllerPath("Admin", "Theme", (session, com) =>
            {
                var ret = new DetailsViewContext();
                ret.Title = "Edit Theme";

                ret.Tabs.Add(new DetailsViewTab("Colours", WebIcon.Duotone.Palette, (component) =>
                {
                    var theme = CoreData.Themes.Current().FirstOrDefault(s => s.Id == component.Id) ?? new Theme();
                    var ret = new PocoDetailsViewTabFormPanel(theme, String.Join(",", theme.GetType().GetProperties().Select(s => s.Name).Where(w => w != "Id" && w != "WebUrl")), delegate
                    {
                        if (CoreData.Themes.Current().Contains(theme))
                        {
                            CoreData.Themes.Save();
                        }
                        else
                        {
                            CoreData.Themes.Current().Add(theme);
                            CoreData.Themes.Save();
                        }
                        component.Component.JSRuntime.InvokeAsync<bool>("reloadTheme", new object[] { theme.Id });
                    });
                    return ret;
                }));

                return ret;
            }, "admin")
            { Icon = WebIcon.Duotone.PaintRoller };

            CoreUI.ControllerPaths.RegisterView(new ActionControllerPath("qr", "code", async (x, y) => {
                var lightColor = "#ffffff";
                var darkColor = "#000000";
                if (x.Request.Query["lightColor"].Count > 0) { lightColor = x.Request.Query["lightColor"]; }
                if (x.Request.Query["darkColor"].Count > 0) { darkColor = x.Request.Query["darkColor"]; }
                var bytes = QRCodes.GenerateQRCodeBytes(x.Request.Query["value"], lightColor, darkColor);
                return x.File(bytes, "image/png");
            }));



            CoreUI.ControllerPaths.RegisterView(new ActionControllerPath("user", "mobileqr", async (x, y) => {
                var data = "https://" + x.Request.Host;
                var platform = new Platform()
                {
                    BaseUrl = data,
                    Name = Settings.Current().Platform.Name,
                    UserName = y.CurrentUser?.DisplayName,
                    Email = y.CurrentUser?.Email,
                };
                var bytes = QRCodes.GenerateQRCodeBytes(JsonConvert.SerializeObject(platform));
                return x.File(bytes, "image/png");
            }));

            CoreUI.DetailsViews.RegisterTab(typeof(UserGroup), new DetailsViewTab("Members", WebIcon.Duotone.Users, (com) => {
                return new DetailsViewTabListPanel("Name",RoleLogic.UsersInGroup(com.Session, (com.Model as UserGroup)).Select(s => new { Name = s.DisplayName }).AsQueryable<object>(), null);
            }));

            CoreUI.DetailsViews.RegisterTab(typeof(DynamicDefinition), new DetailsViewTab("Form Editor", WebIcon.Duotone.ClipboardListwithCheck, (com) => {
                var id = (com.Model as DynamicDefinition).Id.ToString();
                return new DetailsBlazorTabView(typeof(DynamicDefinitionEditorComponent), new List<KeyValuePair<string, object>>() { new KeyValuePair<string, object>("TypeId", id) });
            }));


            CoreUI.DetailsViews.RegisterTab(typeof(UserGroup), new DetailsViewTab("Permissions", WebIcon.Duotone.UserTie, (com) => {
                var id = com.Component.Id;
                return new DetailsBlazorTabView(typeof(GroupPermissionEditorComponent), new List<KeyValuePair<string, object>>() { new KeyValuePair<string, object>("GroupId", id) });
            }));

            CoreUI.Navigation.RegisterNavItem("Dictionaries", WebIcon.Duotone.book, "/core/dictionary/index", CoreUI.Navigation.Location.Admin);

            if (Settings.Current().Platform.MultiTenantMode)
            {
                CoreUI.Navigation.RegisterNavItem("Tenants", WebIcon.Duotone.PeopleCarry, "/core/tenant/index", CoreUI.Navigation.Location.Admin);
            }


            CoreUI.Navigation.RegisterNavItem("Comms", WebIcon.Duotone.bullhorn, "/core/communicationlog/home", CoreUI.Navigation.Location.Admin);
            CoreUI.Navigation.RegisterNavItem("Data Store", WebIcon.Duotone.Database, "/core/datastoreentity/index", CoreUI.Navigation.Location.Admin);
            CoreUI.Navigation.RegisterNavItem("Groups", WebIcon.Duotone.UsersClass, "/core/usergroup/index", CoreUI.Navigation.Location.Admin);
            CoreUI.Navigation.RegisterNavItem("Dynamics", WebIcon.Duotone.BookofSpells, "/core/dynamicapp/listing", CoreUI.Navigation.Location.Admin);

            CoreUI.Navigation.RegisterNavItem("Apps", WebIcon.Duotone.PhoneandLaptop, "/core/mobileapp/home", CoreUI.Navigation.Location.Admin);
            CoreUI.Navigation.RegisterNavItem("Devices", WebIcon.Duotone.MobilePhone, "/core/mobiledevice/home", CoreUI.Navigation.Location.Admin);

            
                CoreUI.DetailsViews.RegisterTab(typeof(Organisation), new DetailsViewTab("Members", WebIcon.Duotone.Users, (com) => {
                    var dic = new Dictionary<string, object>();
                    dic.Add("Level", PreferenceLevel.Organisation);
                    dic.Add("ContextMode", EntityManagerComponent.DisplayContext.OrganisationEditor);
                    dic.Add("Organisation", com.Model);
                    return new DetailsBlazorTabView(typeof(EntityManagerComponent), dic.ToList());
                }));
            CoreUI.ControllerPaths.RegisterView(new DetailsControllerPath("tenant", "manager", (sess, com) => {
                var ret = new DetailsViewContext();
                ret.Title = (sess.CurrentTenant?.Name ?? "Tenant") + " Manager";
                var dsLogic = new DataStoreLogic(sess);

                foreach (var tenantTab in CoreUI.TenantViews.TenantManagerTabs)
                {
                    ret.Tabs.Add(tenantTab.Tab);
                }

                ret.Tabs.Add(new DetailsViewTab("Settings", WebIcon.Duotone.cogs, (com) =>
                {
                    var ob = com.Session.CurrentTenant;
                    return new PocoDetailsViewTabFormPanel(ob, ob.AllEditPropertyNames(), delegate {
                        sess.SaveChanges();
                    });
                }));

                ret.Tabs.Add(new DetailsViewTab("Users", WebIcon.Duotone.Users, (com) =>
                {
                    var ret = new DetailsBlazorTabView(typeof(UserManagerComponent));
                    return ret;
                }));

                ret.Tabs.Add(new DetailsViewTab("Groups", WebIcon.Duotone.UsersClass, (com) =>
                {
                    return new DetailsViewTabListPanel(typeof(UserGroup));
                }));

                ret.Tabs.Add(new DetailsViewTab("Dictionaries", WebIcon.Duotone.book, (com) =>
                {
                    return new DetailsViewTabListPanel(typeof(Dictionary));
                }));

                ret.Tabs.Add(new DetailsViewTab("Organisations", WebIcon.Duotone.Sitemap, (com) =>
                {
                    return new DetailsViewTabListPanel(typeof(Organisation));
                }));

                ret.Tabs.Add(new DetailsViewTab("Preferences", WebIcon.Duotone.HorizontalSliders, (com) =>
                {
                    var dic = new Dictionary<string, object>();
                    dic.Add("Level", PreferenceLevel.Tenant);
                    dic.Add("ContextMode", EntityManagerComponent.DisplayContext.TenantManager);
                    return new DetailsBlazorTabView(typeof(EntityManagerComponent), dic.ToList());
                }));

                if (EntityProcess.Processes.Any())
                {
                    ret.Tabs.Add(new DetailsViewTab("Approvals", WebIcon.Duotone.UserCheck, delegate
                    {
                        return new DetailsBlazorTabView(typeof(ApprovalsManager), new List<KeyValuePair<string, object>>()
                        {

                        });
                    }));
                }

                foreach (var settingType in CoreData.TenantSettings.TenantSettingsTypes.Where(w => w.Location != CoreData.TenantSettings.Location.TenantAdmin))
                {
                    ret.Tabs.Add(new DetailsViewTab(settingType.DisplayName, settingType.Icon, (com) =>
                    {
                        var ob = sess.GetTenantSetting(settingType.Type);
                        return new PocoDetailsViewTabFormPanel(ob, ob.AllEditPropertyNames(), delegate {
                            sess.SetTenantSetting(ob);
                        });
                    }));
                }

                return ret;
            },Constants.PermissionNames.TenantAdmin));
            /*
            CoreUI.DetailsViews.RegisterTab(typeof(Organisation), new DetailsViewTab("Preferences", WebIcon.Duotone.HorizontalSliders, (com) =>
            {
                var dic = new Dictionary<string, object>();
                dic.Add("Level", PreferenceLevel.Organisation);
                dic.Add("ContextMode", EntityManagerComponent.DisplayContext.OrganisationEditor);
                dic.Add("Organisation", com.Model);
                return new DetailsBlazorTabView(typeof(EntityManagerComponent), dic.ToList());
            }));*/

            //Mobile Actions
            /*
       if (true)
        {


            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    component.ShowLoading();
                    await model.DeviceLogic(component.Session.CurrentUser, component.Session).KillApp();
                    component.HideLoading();
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Restart App",
                Icon = WebIcon.Duotone.TrashRestore
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    component.ShowLoading();
                    await model.DeviceLogic(component.Session.CurrentUser, component.Session).ClearLog();
                    component.HideLoading();
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Clear Logs",
                Icon = WebIcon.Duotone.Trash
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    component.ShowLoading();
                    await model.DeviceLogic(component.Session.CurrentUser, component.Session).Logout();
                    component.HideLoading();
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Logout",
                Icon = WebIcon.Duotone.SignOut
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    component.ShowLoading();
                    await model.DeviceLogic(component.Session.CurrentUser, component.Session).PopNavigation(false, false);
                    component.HideLoading();
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Navigate Back",
                Icon = WebIcon.Duotone.SendBackward
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    var inputForm = new InputDialogueModel("Device Alert", "Complete the following from to send an Alert to the remote device.", "Send");
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Title", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Message", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Button Title", InputDialogueInputType.Text));
                    var result = await component.Utility.Modal.InputDialogue.Show(inputForm);
                    if (result.Confirmed)
                    {
                        component.ShowLoading();
                        await model.DeviceLogic(component.Session.CurrentUser, component.Session).Alert(result.GetValue<string>(0), result.GetValue<string>(1), result.GetValue<string>(2));
                        component.HideLoading();
                    }

                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Alert",
                Icon = WebIcon.Duotone.SensorAlert
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    var inputForm = new InputDialogueModel("Device Digalogue", "Complete the following from to send an Dialogue to the remote device.", "Send");
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Title", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Question", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Confirm Title", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Cancel Title", InputDialogueInputType.Text));
                    var result = await component.Utility.Modal.InputDialogue.Show(inputForm);
                    if (result.Confirmed)
                    {
                        component.ShowLoading();
                        var resp = await model.DeviceLogic(component.Session.CurrentUser, component.Session).Dialogue(result.GetValue<string>(0), result.GetValue<string>(1), result.GetValue<string>(2), result.GetValue<string>(3));
                        component.HideLoading();
                        if ((bool)resp.Response == true)
                        {
                            await component.Utility.Modal.Alert.Show("Response", "The remote user responded positivly.");
                        }
                        if ((bool)resp.Response == true)
                        {
                            await component.Utility.Modal.Alert.Show("Response", "The remote user responded negativly.");
                        }
                        if (!resp.Complete)
                        {
                            await component.Utility.Modal.Alert.Show("Response", "The remote device did not respond in time.");
                        }
                    }
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Dialogue",
                Icon = WebIcon.Duotone.QuestionCircle
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    var inputForm = new InputDialogueModel("Device Digalogue", "Complete the following from to send an Dialogue to the remote device.", "Send");
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Title", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Options (CSV)", InputDialogueInputType.Text));
                    inputForm.Inputs.Add(new InputDialogueModel.Input("Cancel Title", InputDialogueInputType.Text));
                    var result = await component.Utility.Modal.InputDialogue.Show(inputForm);
                    if (result.Confirmed)
                    {
                        component.ShowLoading();
                        var response = await model.DeviceLogic(component.Session.CurrentUser, component.Session).SelectionSheet(result.GetValue<string>(0), result.GetValue<string>(2), result.GetValue<string>(1).Split(',').ToList());
                        component.HideLoading();
                        if (!response.Complete)
                        {
                            await component.Utility.Modal.Alert.Show("Response", "The remote device did not respond in time.");
                        }
                        else
                        {
                            var responseModel = response.Response as MobileAction.Actions.SelectionSheet.Response;
                            if (!responseModel.Cancelled)
                            {
                                await component.Utility.Modal.Alert.Show("Response", "The remote user selected " + responseModel.Value + ".");
                            }
                            else
                            {
                                await component.Utility.Modal.Alert.Show("Response", "The remote user dismissed the action sheet.");
                            }
                        }
                    }
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Selection Sheet",
                Icon = WebIcon.Duotone.List
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    var log = await model.DeviceLogic(component.Session.CurrentUser, component.Session).RequestLog(false, 100);
                    var res = log.Response as List<string>;
                    if (res != null)
                    {
                        await component.Utility.Modal.Alert.Show("Device Log", String.Join(Environment.NewLine, res));

                    }
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Get Logs",
                Icon = WebIcon.Duotone.Newspaper
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    var url = await component.Utility.Modal.InputDialogue.Show("Send URL", "Which web address do you want to open on the remot device?", "Web Address", InputDialogueInputType.Text);
                    if (url.Confirmed)
                    {
                        component.ShowLoading();
                        var response = await model.DeviceLogic(component.Session.CurrentUser, component.Session).OpenUrl(url.GetValue<string>(0), false, false, null, null, null, null);
                        component.HideLoading();
                        if (response.Complete)
                        {
                            await component.Utility.Modal.Alert.Show("Response", "The url was opened on the remote device.");
                        }
                        else
                        {
                            await component.Utility.Modal.Alert.Show("Response", "The remote device did not respond in time.");
                        }
                    }
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Open Url",
                Icon = WebIcon.Duotone.Globe
            }, (session) => {
                return true;
            });


            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    model.DeviceLogic(component.Session.CurrentUser, component.Session).UpdateSettings(new MobileSettings());
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Update Settings",
                Icon = WebIcon.Duotone.cogs
            }, (session) => {
                return true;
            });

            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    component.ShowLoading();
                    var response = await model.DeviceLogic(component.Session.CurrentUser, component.Session).Screenshot(Data.DTO.Mobile.MobileAction.Actions.Screenshot.Qualities.Original);
                    component.HideLoading();
                    var data = response.Response as byte[];
                    if (data != null)
                    {
                        var base64 = Convert.ToBase64String(data);
                        await component.Lightbox("data:image/png;base64," + base64);
                    }
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Take Screenshot",
                Icon = WebIcon.Duotone.PolaroidImage
            }, (session) => {
                return true;
            });


            CoreUI.DetailsViews.RegisterAction(typeof(MobileDevice), new DetailsViewActions()
            {
                Action = async (component, m) => {
                    var model = m as MobileDevice;
                    var response = await model.DeviceLogic(component.Session.CurrentUser, component.Session).GetDataFolderListing();
                    return new DetailsViewActions.Response();
                },
                Type = DetailsViewActions.ActionTypes.Action,
                Name = "Check File System",
                Icon = WebIcon.Duotone.FolderTree
            }, (session) => {
                return true;
            });
        }*/
            var settings = new DetailsControllerPath("Admin", "Settings", (session, component) =>
            {
                var ret = new DetailsViewContext();
                ret.ActionProvider = (com) => {
                    var ret = new List<CoreLogic.TypeActions.EntityInstanceAction>();
                    ret.Add(new CoreLogic.TypeActions.EntityInstanceAction("Restart Application", WebIcon.Duotone.PowerOff, async (ui, instance) => {
                        ui.Session.AppLifetime.StopApplication();
                        return new EntityActionResult(true);
                    }));
                    return ret;
                };
                ret.Title = "System Settings";
                var settings = Settings.Current();
                var nodes = typeof(Settings).GetProperties().Where(w => w.PropertyType.IsSubclassOf(typeof(SettingsNode))).ToList();
                var count = GC.GetTotalMemory(false);
                var me = Process.GetCurrentProcess();
                var ram = me.WorkingSet64;
                var cpu = me.TotalProcessorTime.TotalSeconds;
                GC.WaitForPendingFinalizers();
                foreach (var node in nodes)
                {
                    var meta = node.Meta();
                    ret.Tabs.Add(new DetailsViewTab(node.Name, WebIcon.FromString(meta.Icon), (component) =>
                    {
                        var ret = new PocoDetailsViewTabFormPanel(node.GetGetMethod().Invoke(settings, null), String.Join(",", node.PropertyType.GetProperties().Select(s => s.Name)), delegate
                        {
                            settings.Save();
                        });
                        return ret;
                    }));
                }
                return ret;
            }, "admin")
            { Icon = WebIcon.Duotone.Wrench, EnableMenu = true };

            var info = new DetailsControllerPath("Admin", "Diagnostics", (session, component) => {
                var ret = new DetailsViewContext();
                ret.Title = "Diagnostics";
                ret.Tabs.Add(new DetailsViewTab("Diagnostics", WebIcon.Duotone.Stethoscope, (component) =>
                {
                    var info = new InfoViewContext(new Diagnostics(), session);
                    info.Sections = info.GenerateSections(session.Data);
                    info.UpdateIntervalSeconds = 1;
                    var ret = new InfoViewViewTabPanel(info);
                    return ret;
                }));
                ret.Tabs.Add(new DetailsViewTab("Framework", WebIcon.Duotone.Tools, (component) =>
                {
                    var ass = BaseDB.LoaddedAssemblies().Where(w => w.FullName.Contains("Molten") && !w.FullName.Contains("Plugin")).Select(s => new { Name = s.FullName.Split(',')[0].Replace(".", " > ") + "   [" + System.Diagnostics.FileVersionInfo.GetVersionInfo(s.Location).FileVersion + "]" }).ToList();
                    var ret = new DetailsViewTabListPanel("Name", ass.OrderBy(o => o.Name).Cast<object>().AsQueryable(), null, null);
                    return ret;
                }));
                ret.Tabs.Add(new DetailsViewTab("Plugins", WebIcon.Duotone.PuzzlePiece, (component) =>
                {
                    var ass = BaseDB.LoaddedAssemblies().Where(w => w.FullName.Contains("Molten") && w.FullName.Contains("Plugin")).Select(s => new { Name = s.FullName.Split(',')[0].Replace(".", " > ") + "   [" + System.Diagnostics.FileVersionInfo.GetVersionInfo(s.Location).FileVersion + "]" }).ToList();
                    var ret = new DetailsViewTabListPanel("Name", ass.OrderBy(o => o.Name).Cast<object>().AsQueryable(), null, null);
                    return ret;
                }));
                ret.Tabs.Add(new DetailsViewTab("Output", WebIcon.Duotone.Terminal, (component) =>
                {
                    return new DetailsBlazorTabView(typeof(DebugOutputComnponent));
                }));
                return ret;
            }, "admin")
            { Icon = WebIcon.Duotone.Stethoscope, EnableMenu = true };

            CoreLogic.TypeActions.RegisterTypeAction(typeof(UserAdminModel), new CoreLogic.TypeActions.EntityInstanceAction("Reload Permissions", WebIcon.Duotone.AlternateSync, async (ui, model) => {
                await ui.ShowLoading("Reloading permission caches..");
                await RoleLogic.Init(ui.Session, true);
                await ui.HideLoading();
                return new EntityActionResult(true);
            }), "Reload Permissions Caches");
                   

            var userManager = new DetailsControllerPath("Admin", "Users", (session, component) => {
                var ret = new DetailsViewContext();
                ret.Model = new UserAdminModel();
                ret.Title = "User Manager";
                ret.Tabs.Add(new DetailsViewTab("Users", WebIcon.Duotone.Users, (component) =>
                {
                    var ret = new DetailsBlazorTabView(typeof(UserManagerComponent), new List<KeyValuePair<string, object>>() { new KeyValuePair<string, object>("EditAllTenants", true) });
                    return ret;
                })); ;

                ret.Tabs.Add(new DetailsViewTab("Online", WebIcon.Duotone.Globe, (component) =>
                {
                    var ret = new DetailsBlazorTabView(typeof(ActiveSessionsComponent));
                    return ret;
                })); ;
                return ret;
            }, "admin")
            { Icon = WebIcon.Duotone.Users, EnableMenu = true };
            CoreUI.ControllerPaths.RegisterView(new ActionControllerPath("admin", "impersonate", async (controller, session) => {
                var userid = controller.RouteData.Values["id"].ToString();
                var user = session.Data.Users.IgnoreQueryFilters().Single(s => s.Id == userid);
                var isADMIN = session.IsInRole(Constants.PermissionNames.SuperAdmin);

                if (isADMIN || user.Email == session.CurrentUser.Email)
                {
                    await session.SignInManager.SignInAsync(user, false);
                }

                return controller.Redirect("/");
            }));


            //var tasks = new ListingControllerPath("Admin", "Tasks", (session, com) =>
            //{
            //    var models = CoreLogic.ScheduledTasks.Tasks.AsQueryable();
            //    return new ListingViewContext("Name,LastRun,LastDuration,InProgress,NextRun,Failed", "",null, models, typeof(TaskContext), session);
            //}, "admin")
            //{ Icon = WebIcon.Duotone.AlternateTasks, EnableMenu = true };

            var entities = new ListingControllerPath("Admin", "Entities", (session, com) =>
            {
                var data = BaseDB.DataTypes.Select(s => new
                {
                    Name = s.Name.AddSpaces(),
                    Properties = s.GetProperties().Where(w => w.DeclaringType == s).Count(),
                    Methods = s.GetMethods().Where(w => w.DeclaringType == s).Count(),
                    Fields = s.GetFields().Where(w => w.DeclaringType == s).Count(),
                    Records = session.GetModels(s.Name).IgnoreQueryFilters().Count(),
                    Size = session.Data.GetTableSize(s),
                    Url = "/core/" + s.Name + "/home"
                }).ToList().AsQueryable();
                return new ListingViewContext2("Name,Properties,Methods,Records,Size", "Fields", null, data, data.First().GetType(), session, null);
            }, "admin")
            { Icon = WebIcon.Duotone.Bullseye, EnableMenu = true };

            var userEditor = new DetailsControllerPath("Admin", "User", (session, component) =>
            {

                var view = component as DetailsViewComponent;
                var ret = new DetailsViewContext();
                ret.BackUrl = "/core/view/admin/users";
                if (!session.IsAdmin)
                {
                    ret.BackUrl = "/core/view/tenant/manager";
                }
                var user = session.GetUserFromId(view.ControllerViewId);
                if(!session.IsAdmin)
                {
                    if(!session.IsTenantAdmin)
                    {
                        user = null;
                    }
                    else
                    {
                        if(user.Tenant.Id != session.CurrentTenant.Id)
                        {
                            user = null;
                        }
                    }
                }
                ret.Title = user.DisplayName;
                ret.Model = user;
 
                ret.Tabs.Add(new DetailsViewTab("Info", WebIcon.Duotone.Newspaper, (component) =>
                {
                    var info = new UIFactory().Info(user, session);
                    var ret = new InfoViewViewTabPanel(info);
                    return ret;
                }));
                if(session.IsAdmin)
                {
                    ret.Tabs.Add(new DetailsViewTab("Analytics", WebIcon.Duotone.Tachometer, (component) =>
                    {
                        var ret = new DashboardTabPanel(new UIFactory().Dashboard(user, session));
                        return ret;
                    }));
                }
                ret.Tabs.Add(new DetailsViewTab("Edit", WebIcon.Duotone.pencil, (component) =>
                {
                    var ret = new PocoDetailsViewTabFormPanel(user, user.Logic().EditFormFields(session,user), delegate
                    {
                        session.SaveChanges();
                    });
                    return ret;
                }));
                ret.Tabs.Add(new DetailsViewTab("Permissions", WebIcon.Duotone.cog, (component) =>
                {
                    var ret = new DetailsBlazorTabView(typeof(MoltenCore.Web.UI.Components.Admin.UserPermissionEditor), new List<KeyValuePair<string, object>>() {
                 new KeyValuePair<string, object>("UserId", view.ControllerViewId)
                });
                    return ret;
                }));

                ret.Tabs.Add(new DetailsViewTab("Groups", WebIcon.Duotone.UsersClass, (component) =>
                {
                    var ret = new DetailsBlazorTabView(typeof(MoltenCore.Web.UI.Components.Admin.UserGroupEditorComponent), new List<KeyValuePair<string, object>>() {
                 new KeyValuePair<string, object>("UserId", view.ControllerViewId)
                });
                    return ret;
                }));

                foreach (var tab in CoreUI.UserViews.AdminTabs)
                {
                    if (tab.ShouldShow(session))
                    {
                        ret.Tabs.Add(tab.Tab);
                    }
                }

              

                return ret;
            }, "admin," + Constants.PermissionNames.TenantAdmin);


            var workflow = new DetailsControllerPath("Admin", "Workflow", (session, component) =>
            {
                var ret = new DetailsViewContext();
                ret.Title = "Workflow Manager";

                // Tambahkan tab untuk Workflow Group
                //ret.Tabs.Add(new DetailsViewTab("Workflow Group", WebIcon.Duotone.FolderTree, (component) =>
                //{
                //    return new DetailsBlazorTabView(typeof(WorkflowGroupComponent));
                //}));

                // Tambahkan tab untuk Process Flow Builder
                ret.Tabs.Add(new DetailsViewTab("Process Flow Builder", WebIcon.Duotone.Tools, (component) =>
                {
                    return new DetailsViewTabListPanel(typeof(ProcessFlowBuilder));
                }));

                // Tambahkan tab untuk Application Process Flow
                ret.Tabs.Add(new DetailsViewTab("Application Process Flow", WebIcon.Duotone.Toolbox, (component) =>
                {
                    return new DetailsViewTabListPanel(typeof(ApplicationProcessFlow));
                }));

                // Tambahkan tab untuk Workflow Process Manager
                ret.Tabs.Add(new DetailsViewTab("Workflow Process Manager", WebIcon.Duotone.Users, (component) =>
                {
                    return new DetailsViewTabListPanel(typeof(WorkflowProcessManager));
                }));

                return ret;
            }, "admin")
            { Icon = WebIcon.Duotone.PeopleCarry, EnableMenu = true };

            //CoreUI.Navigation.RegisterNavItem("Workflow", WebIcon.Duotone.PeopleCarry, "/core/workflow/index", CoreUI.Navigation.Location.Admin);

            var calendarSetting = new DetailsControllerPath("Admin", "BaseCalendar", (session, component) =>
            {
                var ret = new DetailsViewContext();
                ret.Title = "Base Calendar";

                // Tab untuk Financial Year Start-End
                ret.Tabs.Add(new DetailsViewTab("Financial Year", WebIcon.Duotone.Calendar, (component) =>
                {
                    return new DetailsViewTabListPanel(typeof(FinancialYearComponent));
                }));

                // Tab untuk Holiday (Default & Specific)
                ret.Tabs.Add(new DetailsViewTab("Holiday Limits", WebIcon.Duotone.Umbrella, (component) =>
                {
                    return new DetailsViewTabListPanel(typeof(HolidaySettingsComponent));
                }));

                // Tab untuk Working Hours & Weekend (Default & Specific)
                //ret.Tabs.Add(new DetailsViewTab("Working Hours", WebIcon.Duotone.CLock, (component) =>
                //{
                //    return new DetailsViewTabListPanel(typeof(WorkingHoursComponent));
                //}));

                return ret;
            }, "admin")
            { Icon = WebIcon.Duotone.Calendar, EnableMenu = true };

        }
    }
}

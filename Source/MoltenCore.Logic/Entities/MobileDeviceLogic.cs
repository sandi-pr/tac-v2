using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.System.Mobile;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Text;

namespace MoltenCore.Logic.Entities
{
    public class MobileDeviceLogic : BaseEntityLogic<MobileDevice>
    {
        public MobileDeviceLogic(Type type) : base(type) { }

        public override void Setup()
        {
            
            /*  
            CoreLogic.TypeActions.RegisterInstanceAction(typeof(MobileDevice),
               new CoreLogic.TypeActions.EntityInstanceAction("Alert", WebIcon.Duotone.truck, async (ui, instance) => {
                   var model = instance as MobileDevice;
                   var inputForm = new InputDialogueModel("Device Alert", "Complete the following from to send an Alert to the remote device.", "Send");
                   inputForm.Inputs.Add(new InputDialogueModel.Input("Title", InputDialogueInputType.Text));
                   inputForm.Inputs.Add(new InputDialogueModel.Input("Message", InputDialogueInputType.Text));
                   inputForm.Inputs.Add(new InputDialogueModel.Input("Button Title", InputDialogueInputType.Text));
                   var result = await ui.Utility.Modal.InputDialogue.Show(inputForm);
                   if (result.Confirmed)
                   {
                       component.ShowLoading();
                       await model.DeviceLogic(component.Session.CurrentUser, component.Session).Alert(result.GetValue<string>(0), result.GetValue<string>(1), result.GetValue<string>(2));
                       component.HideLoading();
                   }

                   return new CoreLogic.TypeActions.EntityInstanceAction.Response(true);
               }), "", (session, y) => {
                   return true;
               });
                        CoreLogic.TypeActions.RegisterInstanceAction(typeof(MobileDevice),
                            new CoreLogic.TypeActions.EntityInstanceAction("Clear Logs", WebIcon.Duotone.truck, async (ui, instance) => {
                                var model = instance as MobileDevice;
                                ui.ShowLoading();
                                await model.DeviceLogic(ui.Session.CurrentUser, ui.Session).ClearLog();
                                ui.HideLoading();
                                return new CoreLogic.TypeActions.EntityInstanceAction.Response(true);
                            }), "", (session, y) => {
                                return true;
                            });

                        CoreLogic.TypeActions.RegisterInstanceAction(typeof(MobileDevice),
                            new CoreLogic.TypeActions.EntityInstanceAction("Logout", WebIcon.Duotone.truck, async (ui, instance) => {
                                var model = instance as MobileDevice;
                                ui.ShowLoading();
                                await model.DeviceLogic(ui.Session.CurrentUser, ui.Session).Logout();
                                ui.HideLoading();
                                return new CoreLogic.TypeActions.EntityInstanceAction.Response(true);
                            }), "", (session, y) => {
                                return true;
                            });

                        CoreLogic.TypeActions.RegisterInstanceAction(typeof(MobileDevice),
                            new CoreLogic.TypeActions.EntityInstanceAction("Navigate Back", WebIcon.Duotone.truck, async (ui, instance) => {
                                var model = instance as MobileDevice;
                                ui.ShowLoading();
                                await model.DeviceLogic(ui.Session.CurrentUser, ui.Session).PopNavigation(false, false);
                                ui.HideLoading();
                                return new CoreLogic.TypeActions.EntityInstanceAction.Response(true);
                            }), "", (session, y) => {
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
                   }*/
            base.Setup();
        }
    }
}

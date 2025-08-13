using Microsoft.EntityFrameworkCore;
using MoltenCore.Attributes;
using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Security;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Data.SQL.Entities.System.Approval;
using MoltenCore.Logic.Entities;
using MoltenCore.Utility;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MoltenCore.Logic
{
    public class EntityProcess
    {
        static List<EntityProcess> _Processes;
        public static List<EntityProcess> Processes
        {
            get
            {
                if (_Processes != null) { return _Processes; }
                var types = BaseDB.DataTypes;
                var ret = new List<EntityProcess>();
                foreach (var type in types)
                {
                    var logic = type.GetBaseEntityLogic();
                    var process = logic.ProcessDefinition();
                    if(process != null)
                    {
                        ret.Add(process);
                    }
                }
                _Processes = ret;
                return ret;
            }
        }


        public EntityProcess(string name, Type entityType, string processFlagProperty)
        {
            Name = name;
            EntityType = entityType;
            ProcessFlagProperty = processFlagProperty;
        }


        public string Name { get; set; }
        public Type EntityType { get; set; }
        public string ProcessFlagProperty { get; set; }
        public List<Stage> Stages { get; set; } = new List<Stage>();
        public bool CanRestart { get; set; }
        public List<AdditionalConditionalValue> CustomConditionalValues { get; set; } = new List<AdditionalConditionalValue>();

        public class AdditionalConditionalValue
        {
            public AdditionalConditionalValue(string name, Type type, WebIcon icon, Func<ISessionService, BaseEntity, Task<object>> val)
            {
                Name = name;
                Icon = icon;
                Type = type;
                GetValue = val;
            }
            public string Name { get; set; }
            public WebIcon Icon { get; set; }
            public Type Type { get; set; }
            public Func<ISessionService, BaseEntity, Task<object>> GetValue { get; set; }
        }

        public Stage AddStage(string name, object key, int step, bool canBackStep, bool canSideStep, bool isFinalStep, Func<IUserInteraction, BaseEntity, Task<Stage.ProcessActionResult>> action = null)
        {
            var s = new Stage(name, key, step, canBackStep, canSideStep, isFinalStep, this, action) { };
            Stages.Add(s);
            return s;
        }

        public Stage CurrentStage(BaseEntity entity)
        {
            var currentFlag = EntityType.GetProperty(ProcessFlagProperty).GetValue(entity);
            var currentStep = Stages.FirstOrDefault(f => f.Key.Equals(currentFlag));
            return currentStep;
        }

        public List<Stage> AvailableStages(BaseEntity entity)
        {
            var currentStep = CurrentStage(entity);
            return AvailableStages(currentStep);
        }

        public List<Stage> AvailableStages(EntityProcess.Stage currentStep)
        {
            if (currentStep != null)
            {
                var ret = new List<Stage>();

                if (currentStep.CanBackStep)
                {
                    ret.AddRange(Stages.Where(w => w.Step == currentStep.Step - 1).ToList());
                }
                if (currentStep.CanSideStep)
                {
                    ret.AddRange(Stages.Where(w => w.Step == currentStep.Step && w != currentStep).ToList());
                }
                if (!currentStep.IsFinalStep)
                {
                    ret.AddRange(Stages.Where(w => w.Step == currentStep.Step + 1).ToList());
                }

                return ret;
            }
            return new List<Stage>();
        }


        public class Stage
        {
            public Stage(string name, object key, int step, bool canBackStep, bool canSideStep, bool isFinalStep, EntityProcess process, Func<IUserInteraction, BaseEntity, Task<ProcessActionResult>> action, string actionName = null)
            {
                Name = name;
                ActionName = actionName ?? name;
                Key = key;
                Step = step;
                CanBackStep = canBackStep;
                CanSideStep = canSideStep;
                IsFinalStep = isFinalStep;
                Process = process;
                ActionDelegate = action;
                Icon = WebIcon.Duotone.Circle;
                var enumIcon = key.EnumIcon();
                if(enumIcon != null)
                {
                    Icon = WebIcon.FromString(enumIcon);
                }
            }
            public string ActionName { get; set; }
            public override string ToString()
            {
                return Name + " [" + Step + "]";
            }
            public EntityProcess Process { get; set; }
            public string Name { get; set; }
            public bool ShowsAction { get; set; } = true;
            public List<Stage> Whitelist { get; set; }
            public object Key { get; set; }
            public int Step { get; set; }
            public bool IsFinalStep { get; set; }
            public bool CanBackStep { get; set; }
            public bool CanSideStep { get; set; }
            public WebIcon Icon { get; set; }
            public Func<IUserInteraction, BaseEntity, Task<ProcessActionResult>> ActionDelegate { get; set; }
            public ColorType? CompleteColor { get; set; }

            public bool Secured { get; set; }

            public async Task<ProcessActionResult> Action(IUserInteraction ui, BaseEntity entity, bool silentSuccess = false, DBUser authRequester = null)
            {
                try
                {
                    var current = entity.GetType().GetProperty(Process.ProcessFlagProperty).GetValue(entity);
                    var currentstage = Process.Stages.First(f => f.Key.Equals(current));

                    if (Key.Equals(current)) { return new ProcessActionResult() { Success = true }; }

                    var availabke = Process.AvailableStages(entity);
                    if (!availabke.Any(a => a.Key.Equals(Key)))
                    {
                        await ui.Error("Invalid Move", "This process workflow is not supported.");
                        return new ProcessActionResult() { Success = true };
                    }
                    await ui.ShowLoading();

                    var approvals = ui.Session.Data.Set<ApprovalGroup>().Include(s => s.UserGroups).ThenInclude(s => s.UserGroup).Include(s => s.Users).ThenInclude(s => s.Approver).Include(s => s.Conditions).Where(w => w.EntityType == entity.GetType().Name && w.StageKey == Key.ToString() && w.Status).ToList();
                    if(approvals.Any())
                    {
                        var approvalLogic = typeof(ApprovalCondition).GetBaseEntityLogic() as ApprovalConditionLogic;
                        ApprovalGroup approvalGroup = null;
                        foreach(var approval in approvals.OrderBy(o => o.Priority))
                        {
                            var matched = new Dictionary<ApprovalCondition, bool>(); 
                            foreach(var condition in approval.Conditions)
                            {
                                var m = await approvalLogic.EvaluateCondition(ui.Session, condition, entity);
                                matched[condition] = m;
                                if (m && approval.TriggerType == Data.SQL.Entities.System.EntityAutomation.TriggerTypes.Any) { break; }
                            }
                            if (approval.TriggerType == Data.SQL.Entities.System.EntityAutomation.TriggerTypes.Any && matched.Any(a => a.Value == true))
                            {
                                approvalGroup = approval;
                                break;
                            }
                            if (approval.TriggerType == Data.SQL.Entities.System.EntityAutomation.TriggerTypes.All && matched.All(a => a.Value == true))
                            {
                                approvalGroup = approval;
                                break;
                            }
                        }
                        if(approvalGroup != null)
                        {
                            silentSuccess = false;
                            var approvers = new List<DBUser>();
                            foreach (var approv in approvalGroup.UserGroups)
                            {
                                approvers.AddRange(RoleLogic.UsersInGroup(ui.Session, approv.UserGroup));
                            }
                            foreach (var approv in approvalGroup.Users)
                            {
                                approvers.Add(approv.Approver);
                            }
                            var canApprove = approvers.Any(a => a.Id == ui.Session.CurrentUser.Id);
                            await ui.HideLoading();
                            if (canApprove)
                            {
                                var message = "Moving this " + Process.EntityType.Meta().Name + " from " + currentstage.Name + " to " + Name + " requires approval. You are on the list of approvers, would you like to approve now?";
                                var response = await ui.IconDialogue("Approval Needed", message, WebIcon.Duotone.ExclamationCircle, "Approve", "Cancel", ColorType.Warning);
                                if(!response.Confirmed)
                                {
                                    var addReason = await ui.InputDialogue("Reason?", "Would you like to specify a reason for refusing to approve?", "Reason", Data.DTO.Interactions.InputDialogueInputType.MultilineText, null, null, "Yes", "No");
                                    var reason = "";
                                    if(addReason.Confirmed)
                                    {
                                        reason = addReason.Inputs[0].GetValue<string>();
                                    }
                                    var log = new ProcessLog() { ModelId = entity.Id, ModelName = entity.GetType().Name, Type = ProcessLog.LogType.ApprovalRequested, StepName = Name, LogNotes = ui.Session.CurrentUser.DisplayName + " declined to approve the change from '" + currentstage.Name + "' to '" + Name +"'"};
                                    if(reason != ""){ log.LogNotes += " Reason: '" + reason +"'"; }
                                    ui.Session.Data.Add(log);
                                    if (authRequester != null)
                                    {
                                        await CoreLogic.Notifications.EntityDetails.Send(ui.Session, entity, ui.Session.CurrentUser, authRequester, "Declined", "Your request was declined.", WebIcon.Duotone.thumbsup, new Guid[] { entity.Id });
                                    }
                                    ui.Session.SaveChanges();
                                    return new ProcessActionResult() { Success = false };
                                }
                                else
                                {
                                    var confirm = true;
                                    if(approvalGroup.ConfirmIdentity)
                                    {
                                        confirm = await ConfirmUser(ui);
                                    }

                                    if(confirm)
                                    {
                                        var log = new ProcessLog() { ModelId = entity.Id, ModelName = entity.GetType().Name, Type = ProcessLog.LogType.ApprovalRequested, StepName = Name, LogNotes = ui.Session.CurrentUser.DisplayName + " provided approval of the change from '" + currentstage.Name + "' to '" + Name + "'" };
                                        ui.Session.Data.Add(log);
                                        if(authRequester != null)
                                        {
                                            await CoreLogic.Notifications.EntityDetails.Send(ui.Session, entity, ui.Session.CurrentUser, authRequester, "Approved", "Your request was approved.", WebIcon.Duotone.thumbsup, new Guid[] { entity.Id });
                                        }
                                    }
                                    else
                                    {
                                        return new ProcessActionResult() { Success = false };
                                    }
                                }
                            }
                            else
                            {
                                var message = "Moving this " + Process.EntityType.Meta().Name + " from " + currentstage.Name + " to " + Name + " requires approval.";
                                if(approvalGroup.Reason != null && approvalGroup.Reason.Trim() != "")
                                {
                                    message += " This is because '" + approvalGroup.Reason + "'.";
                                }
                                var response = await ui.IconDialogue("Approval Needed", message, WebIcon.Duotone.ExclamationCircle, "Request Approval", "Cancel", ColorType.Warning);
                                if (response.Confirmed)
                                {
                                    var request = await ui.UserPicker("Request Approval", approvers);
                                    if(request.Confirmed)
                                    {
                                        var user = approvers.First(f => f.Id == request.User.Id);
                                        var context = new EntityApprovalNotificationContext() {
                                            EntityId = entity.Id,
                                            EntityType = entity.GetType().Name,
                                            Stage = Key.ToString(),
                                            Sender = ui.Session.CurrentUser.Id
                                        };
                                        var log = new ProcessLog() { ModelId = entity.Id, ModelName = entity.GetType().Name, Type = ProcessLog.LogType.ApprovalRequested, StepName = Name, LogNotes = ui.Session.CurrentUser.DisplayName + " requested that " + user.DisplayName + " approves moving from '" + currentstage.Name + "' to '" + Name + "'" };
                                        ui.Session.Data.Add(log);
                                        ui.Session.SaveChanges();
                                        await CoreLogic.Notifications.ProcessApproval.Send(ui.Session, context, ui.Session.CurrentUser, user, "Approval Request", entity.GetType().Meta().Name + " > " + Key.ToString().AddSpaces());
                                        await ui.IconAlert("Request Sent","Your request for approval has been sent, you will receive a notification when they respond.", WebIcon.Duotone.CheckCircle, "Continue", ColorType.Success);
                                    }
                                }
                                return new ProcessActionResult() { Success = false };
                            }

                        }
                    }

                    await ui.ShowLoading();

                    ProcessActionResult ret = null;
                    if (ActionDelegate != null)
                    {
                        ret =  await ActionDelegate(ui, entity);
                    }
                    else
                    {
                        ret = new ProcessActionResult() { Success = true };
                    }
                    if(ret.Success)
                    {
                        var logic = entity.Logic(ui.Session);
                        await logic.SetNewProcessStage(this);
                        Process.EntityType.GetProperty(Process.ProcessFlagProperty).SetValue(entity, Key);
                        ui.Session.SaveChanges();
                        if (!silentSuccess)
                        {
                            await ui.HideLoading();
                            await ui.IconAlert(Name, "The " + Process.EntityType.Meta().Name + " was successfully marked as " + Name, Icon, "Ok", ColorType.Success);
                        }
                    }
                    else
                    {
                        await ui.HideLoading();
                        await ui.Error(ret.Title ?? "Error", ret.Message ?? "Something has gone wrong!");
                    }
                    await ui.HideLoading();
                    return ret;
                }
                catch (Exception e)
                {
                    await ui.HideLoading();
                    System.Diagnostics.Trace.WriteLine("Crashed during process change " + entity.GetType().Name + " - " + entity.Id + " --- " + e.Message + " --- " + (e.InnerException?.Message ?? "") + "-" + (e.InnerException?.StackTrace ?? "") + " --- " + e.StackTrace);
                    await ui.Error("Error", "Something has gone wrong!");
                    return new ProcessActionResult() { Success = false }; 
                }
            }

            public async Task<bool> ConfirmUser(IUserInteraction ui)
            {
                var user = ui.Session.CurrentUser;
                if(ui.Session.CurrentUser.TwoFactorEnabled)
                {
                    if(ui.Session.CurrentUser.HasConfirmedAuthenticator)
                    {
                        var code = await ui.InputDialogue("Identity Confirmation", "Enter your secure authenticator code below to continue.", "Authenticator Code", Data.DTO.Interactions.InputDialogueInputType.Password);
                        if(code.Confirmed)
                        {
                            var success = await ui.Session.UserManager.VerifyTwoFactorTokenAsync(ui.Session.CurrentUser, ui.Session.UserManager.Options.Tokens.AuthenticatorTokenProvider, code.Inputs[0].Value?.ToString());
                            if (success)
                            {
                                return true;
                            }
                        }
                    }
                    else
                    {
                        await ui.ShowLoading();
                        var code2fa = new TwoFactorCode();
                        await user.Logic().Email.TwoFactorCode(ui.Session, user, code2fa.Code);
                        await ui.HideLoading(); 
                        var code = await ui.InputDialogue("Identity Confirmation", "A secure code has been sent to your email address, type it below to continue.", "Secure Code", Data.DTO.Interactions.InputDialogueInputType.Password);
                        if (code.Confirmed)
                        {
                            if(code2fa.Code == code.Inputs[0].Value?.ToString())
                            {
                                return true;
                            }
                        }
                    }
                }
                else
                {
                    var code = await ui.InputDialogue("Identity Confirmation", "Confirm your password below to continue.", "Password", Data.DTO.Interactions.InputDialogueInputType.Password);
                    if (code.Confirmed)
                    {
                        var success = await ui.Session.SignInManager.CheckPasswordSignInAsync(user, code.Inputs[0].Value.ToString(), false);
                        if (success.Succeeded)
                        {
                            return true;
                        }
                    }
                }
                var failed = await ui.IconDialogue("Verification Failed", "Your identifiy confirmation failed, would you like to try again?", WebIcon.Duotone.ExclamationTriangle, "Yes", "No", ColorType.Danger);
                if(failed.Confirmed)
                {
                    return await ConfirmUser(ui);
                }
                return false;
            }

            public class ProcessActionResult
            {
                public bool Success { get; set; }
                public string Title { get; set; }
                public string Message { get; set; }
            }
        }
    }
}

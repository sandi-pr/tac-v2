using MoltenCore.Constants.Enums;
using MoltenCore.Data.DTO;
using MoltenCore.Data.DTO.Interactions;
using MoltenCore.Data.DTO.Users;
using MoltenCore.Data.SQL;
using MoltenCore.Data.SQL.Entities;
using MoltenCore.Data.SQL.Entities.System;
using MoltenCore.Logic;
using MoltenCore.TestPortal.Data;
using MoltenCore.Web.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace MoltenCore.TestPortal
{
    public class TestEntityLogic : BaseEntityLogic<TestEntity>
    {
        public TestEntityLogic(Type type) : base(type) { }
        public override EntityProcess ProcessDefinition()
        {
            var process = new EntityProcess("Order Lifecycle", Type, nameof(TestEntity.Status));

            process.CustomConditionalValues.Add(new EntityProcess.AdditionalConditionalValue("Test Property", typeof(int), WebIcon.Duotone.magnet, async (session, entity) =>
            {
                return 4;
            }));

            process.AddStage("Draft",  TestEntity.Statuses.Draft, 0, false, false, false);
            var approved = process.AddStage("Approved",  TestEntity.Statuses.Approved, 1, false, true, false);


            var reject = process.AddStage("Rejected", TestEntity.Statuses.Rejected, 1, false, true, true);
            reject.CompleteColor = ColorType.Danger;
            process.AddStage("Sent",  TestEntity.Statuses.Sent, 2, false, false, false);

            process.AddStage("Paid",  TestEntity.Statuses.Paid, 3, false, true, false);
            process.AddStage("Cancelled",  TestEntity.Statuses.Cancelled, 3, false, true, true);

            process.AddStage("Completed",  TestEntity.Statuses.Completed, 4, true, false, true);

            return process;
        }


        public override void OnPropertyChanged(ISessionService session, BaseEntity entity, PropertyInfo prop)
        {
            var x = entity as TestEntity;
            if (x.Integer > 55) { x.Integer = 55; }
            base.OnPropertyChanged(session, entity, prop);
        }

        public override GantModel GetGanttModels(ISessionService session, IQueryable<BaseEntity> entities)
        {
            var ret = new GantModel();

            var a = DateTime.Now.Date.AddDays(-90);
            var b = DateTime.Now.AddDays(90);

            var pjs = new GanttProject((model) => { }) { Name = "Test Project" };
            ret.Projects.Add(pjs);

            var pjs2 = new GanttEpic((model) => { }) { Name = "Feature #1" };
            pjs.Epics.Add(pjs2);

            var pjs3 = new GanttMilestone((model) => { }) { Name = "Release #!" };
            pjs2.Milestones.Add(pjs3);

            var pjs4 = new GanttMilestone((model) => { }) { Name = "Release #2" };
            pjs2.Milestones.Add(pjs4);

            var pjs5 = new GanttMilestone((model) => { }) { Name = "Release #3" };
            pjs2.Milestones.Add(pjs4);


            int i = 0;
            while (i < 45)
            {
                i++;
                var s = Utility.RandomUtility.Random.Next(-90, 30);
                var e = Utility.RandomUtility.Random.Next(s, 90);
                pjs3.Tasks.Add(new GanttTask((model) => {
                    model.Start = a.AddDays(s);
                    model.End = a.AddDays(e);
                    model.ShiftHandler = (x) => { return new GanttItem.ChangeResponse() { Success = true }; };
                    model.ResizeHander = (x) => { return new GanttItem.ChangeResponse() { Success = true }; };
                    model.Name = "#" + i + " Some longish Task Name...";
                    (model as GanttTask).Users = UserModel(session);
                }));
            }

            i = 0;
            while (i < 66)
            {
                i++;
                var s = Utility.RandomUtility.Random.Next(-90, 30);
                var e = Utility.RandomUtility.Random.Next(s, 90);
                pjs4.Tasks.Add(new GanttTask((model) => {
                    model.Start = a.AddDays(s);
                    model.End = a.AddDays(e);
                    model.ShiftHandler = (x) => { return new GanttItem.ChangeResponse() { Success = true }; };
                    model.ResizeHander = (x) => { return new GanttItem.ChangeResponse() { Success = true }; };
                    model.Name = "#" + i + " Some longish Task Name...";
                    (model as GanttTask).Users = UserModel(session);
                }));
            }

            i = 0;
            while (i < 33)
            {
                i++;
                var s = Utility.RandomUtility.Random.Next(-90, 30);
                var e = Utility.RandomUtility.Random.Next(s, 90);
                pjs5.Tasks.Add(new GanttTask((model) => {
                    model.Start = a.AddDays(s);
                    model.End = a.AddDays(e);
                    model.ShiftHandler = (x) => { return new GanttItem.ChangeResponse() { Success = true }; };
                    model.ResizeHander = (x) => { return new GanttItem.ChangeResponse() { Success = true }; };
                    model.Name = "#" + i + " Some longish Task Name...";
                    (model as GanttTask).Users = UserModel(session);
                 }));
            }

            return ret;
        }

        public List<User> UserModel(ISessionService session)
        {
            var users = session.Data.Users.ToList();
            var random = Utility.RandomUtility.Random.Next(0, users.Count - 1);
            return new List<User>() { users[random].ToModel() };
        }
   
        public override List<KanbanItemModel> KanbanModel(ISessionService session, List<BaseEntity> entities)
        {
            var ret = base.KanbanModel(session, entities);
            foreach (var i in ret)
            {
                var e = i.Model as TestEntity;

                i.Title = "#000" + e.Ref;
                i.Description = e.MultiLineText;
                i.Progress = Utility.RandomUtility.Random.Next(0, 100);
                i.Labels.Add(new KanbanItemModel.Label() { Title = "Client", SubTitle = "AEGIS", Color = ColorType.Purple });
                i.Labels.Add(new KanbanItemModel.Label() { Title = "Back Office", Color = ColorType.Danger });
                i.Labels.Add(new KanbanItemModel.Label() { Title = "Development", Color = ColorType.Brown });

                i.Images.Add(new EntityImage() { ThumbUrl = "https://scontent-lcy1-1.xx.fbcdn.net/v/t39.30808-6/277350865_10229185996774172_4040623045544005805_n.jpg?_nc_cat=109&ccb=1-7&_nc_sid=174925&_nc_ohc=g6MHXv5I1LQAX9v8cyL&tn=qVz8Urb9rtbAcqgt&_nc_ht=scontent-lcy1-1.xx&oh=00_AT94zkBBiK0q0xpzCuG_wDbQi5vYqsp1AN3PSwRuU-7EQA&oe=628D9AA0" });
                i.Images.Add(new EntityImage() { ThumbUrl = "https://scontent-lcy1-1.xx.fbcdn.net/v/t39.30808-6/256800450_10228427065321360_2683322896811730513_n.jpg?_nc_cat=110&ccb=1-7&_nc_sid=174925&_nc_ohc=581xcrgbR7oAX9Y_8v7&_nc_ht=scontent-lcy1-1.xx&oh=00_AT_m-r_4qIKlIRLX0MYMT9Uptl1HMT_DmnpqAOdX7yvuvw&oe=628CBE3C" });
                i.Users.Add(session.CurrentUser.ToModel());
            }

            return ret;
        }

        /*
        public override List<EntityStage> StageProgress(ISessionService session, BaseEntity entity)
        {
            ProcessDefinition(session, entity);
            var ret = new List<EntityStage>();

            ret.Add(new EntityStage("Requested", WebIcon.Duotone.asterisk.CssClass,true, "The request has been created."));
            ret.Add(new EntityStage("Accepted", WebIcon.Duotone.thumbsup.CssClass, false, "The team have accepted the request."));
            ret.Add(new EntityStage("In Development", WebIcon.Duotone.Wrench.CssClass, false, "The request has been sent to developers."));
            ret.Add(new EntityStage("Feedback Requested", WebIcon.Duotone.Hands.CssClass, false, "Feedback has been requested."));
            ret.Add(new EntityStage("Completed", WebIcon.Duotone.CheckBadge.CssClass, false, "The request has been completed."));

            return ret;
        }*/
        public override List<EntityListCounter> RowCounters(ISessionService oldSession, List<Guid> ids, List<BaseEntity> entities)
        {
            var ret = base.RowCounters(oldSession, ids, entities);

            ret.Add(new EntityListCounter()
            {
                Name = "Random Number",
                Icon = WebIcon.Duotone.Question.CssClass,
                Rows = ids.Select(s => new EntityListCounter.Row()
                {
                    Badge = Utility.RandomUtility.Random.Next(1,200).ToString(),
                    Id = s,
                     Color = (Constants.Enums.ColorType)Utility.RandomUtility.Random.Next(0, 11)
                }).ToList()
            });

            return ret;
        }
        public override bool PropertyIsHiden(ISessionService session, BaseEntity entity, string propertyName)
        {
            if (propertyName == nameof(TestEntity.NullablePercent)) { return true; }
            return base.PropertyIsHiden(session, entity, propertyName);
        }

        public override List<ListItem> GetDropdownDataSource(ISessionService session, BaseEntity entity, string property)
        {
            if(property == nameof(TestEntity.MultiSelect) || property == nameof(TestEntity.Dropdown)) 
            { 
                //return new List<ListItem>() { new ListItem("a", "a"), new ListItem("b", "b"), }; 
            }
            return base.GetDropdownDataSource(session, entity, property);
        }

        public override List<ListingReport> ListingReports(ISessionService session, IQueryable<BaseEntity> currentQuery)
        {
            return new List<ListingReport>()
            {
                new ListingReport("Test Report", WebIcon.Duotone.AlternateCommentSmile, "Desct", (session) =>
                {
                    return currentQuery.Cast<TestEntity>().Where(w => w.Integer > 10).Cast<BaseEntity>();
                })
            };
        }

        public const string TestDictionaryKey = "TestDicKey";
        public const string TestDicSubDickKey = "TestDicSubDickKey";
        public override void Setup()
        {
            CoreLogic.Reports.RegisterReport("Test Report", "test_report_1", "Test Report", "Test Cat A", WebIcon.Duotone.magic, async (session, context) => {

                var from = context.GetValue<DateTime>("From");
                var to = context.GetValue<DateTime>("To");

                var ret = new Report();
                var page = ret.AddPage("Main");
                var page2 = ret.AddPage("Sub");

                var header = page.AddHeader(nameof(TestEntity.Id), nameof(TestEntity.Ref), nameof(TestEntity.Key), nameof(TestEntity.LastUpdated));
                var header2 = page2.AddHeader(nameof(TestEntity.Id), nameof(TestEntity.Ref), nameof(TestEntity.Key), nameof(TestEntity.LastUpdated));

                foreach (var item in session.Data.Set<TestEntity>().Where(w => w.Created > from && w.Created < to).Take(100).ToList())
                {
                    var row = page.AddRow();
                    row.AddCell(item.Id);
                    row.AddCell(item.Ref);
                    row.AddCell(item.Key);
                    row.AddCell(item.LastUpdated);

                    var row2 = page2.AddRow();
                    row2.AddCell(item.Id);
                    row2.AddCell(item.Ref);
                    row2.AddCell(item.Key);
                    row2.AddCell(item.LastUpdated);
                }

                return ret;
            }, (session) => {
                var ret = new ReportContext();
                ret.AddControl("From", DateTime.Now.AddDays(-7), ReportContext.Control.Types.Date);
                ret.AddControl("To", DateTime.Now.AddDays(7), ReportContext.Control.Types.Date);
                return ret;
            });

            CoreLogic.Reports.RegisterReport("Test Report", "test_report_1", "Test Report", "Test Cat B", WebIcon.Duotone.magic, async (session, context) => {

                var from = context.GetValue<DateTime>("From");
                var to = context.GetValue<DateTime>("To");

                var ret = new Report();
                var page = ret.AddPage("Main");
                var page2 = ret.AddPage("Sub");

                var header = page.AddHeader(nameof(TestEntity.Id), nameof(TestEntity.Ref), nameof(TestEntity.Key), nameof(TestEntity.LastUpdated));
                var header2 = page2.AddHeader(nameof(TestEntity.Id), nameof(TestEntity.Ref), nameof(TestEntity.Key), nameof(TestEntity.LastUpdated));

                foreach (var item in session.Data.Set<TestEntity>().Where(w => w.Created > from && w.Created < to).Take(100).ToList())
                {
                    var row = page.AddRow();
                    row.AddCell(item.Id);
                    row.AddCell(item.Ref);
                    row.AddCell(item.Key);
                    row.AddCell(item.LastUpdated);

                    var row2 = page2.AddRow();
                    row2.AddCell(item.Id);
                    row2.AddCell(item.Ref);
                    row2.AddCell(item.Key);
                    row2.AddCell(item.LastUpdated);
                }

                return ret;
            }, (session) => {
                var ret = new ReportContext();
                ret.AddControl("From", DateTime.Now.AddDays(-7), ReportContext.Control.Types.Date);
                ret.AddControl("To", DateTime.Now.AddDays(7), ReportContext.Control.Types.Date);
                return ret;
            });
            var testdic = CoreLogic.Dictionaries.RegisterDictionary("Test Dick", TestDictionaryKey, "A DESC!!", WebIcon.Duotone.Squirrel);
            var member = testdic.AddMember("Member 1", "mem1", WebIcon.Duotone.Stars, "#c1c1c1");

            var member1_1 = member.AddMember("Member 1", "mem1", WebIcon.Duotone.Stars, "#c1c1c1");
            var member1_2 = member.AddMember("Member 2", "mem2", WebIcon.Duotone.Stars, "#c1c1c1");
            var member1_3 = member.AddMember("Member 3", "mem3", WebIcon.Duotone.Stars, "#c1c1c1");

            var member1_1_1 = member1_1.AddMember("Member 1", "mem1", WebIcon.Duotone.Stars, "#c1c1c1");
            var member1_1_2 = member1_1.AddMember("Member 2", "mem2", WebIcon.Duotone.Stars, "#c1c1c1");
            var member1_1_3 = member1_1.AddMember("Member 3", "mem3", WebIcon.Duotone.Stars, "#c1c1c1");

            var member2 = testdic.AddMember("Member 2", "mem2", WebIcon.Duotone.StarShooting, "#c1c1c1");
            var member3 = testdic.AddMember("Member 3", "mem3", WebIcon.Duotone.Stethoscope, "#c1c1c1");
            var member4 = testdic.AddMember("Member 4", "mem4", WebIcon.Duotone.starhalf, "#c1c1c1");

            var subdick = testdic.AddDictionary("Under Dick", TestDicSubDickKey, "INSIDE DICK", WebIcon.Duotone.DiceD10);
            var sdmember = subdick.AddMember("Member 1", "mem1", WebIcon.Duotone.Stars, "#c1c1c1");
            var sdmember2 = subdick.AddMember("Member 2", "mem2", WebIcon.Duotone.StarShooting, "#c1c1c1");

            var sdmember_1 = sdmember.AddMember("Member 1", "mem1", WebIcon.Duotone.Stars, "#c1c1c1");
            var sdmember_2 = sdmember.AddMember("Member 2", "mem2", WebIcon.Duotone.Stars, "#c1c1c1");

            var sdmember_1_1 = sdmember.AddMember("Member 1", "mem1", WebIcon.Duotone.Stars, "#c1c1c1");
            var sdmember_1_2 = sdmember.AddMember("Member 2", "mem2", WebIcon.Duotone.Stars, "#c1c1c1");

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TestEntity), new CoreLogic.TypeActions.EntityInstanceAction("Input Dialogue Test", WebIcon.Duotone.List, async (ui, instance) => {
                var inputDialogue = new InputDialogueModel("InputDialogueModel", "InputDialogueModel.", "Next", "Cancel");
                var types = Enum.GetValues(typeof(InputDialogueInputType)).Cast<InputDialogueInputType>();
                foreach (var type in types)
                {
                    var item = new InputDialogueModel.Input(type.ToString(), type, new System.Collections.Generic.List<ListItem>() { new ListItem("Test Item 1", "Test Item 1"), new ListItem("Test Item 2", "Test Item 2") })
                    {
                        Help = "some help",
                        ColumnSpan = 4,
                        DisplayName = type.ToString()
                    };
                    if (item.Type == InputDialogueInputType.MultiSelect)
                    {
                        item.MultiSelectValue = "Test Item 1";
                    }
                    inputDialogue.Inputs.Add(item);
                }
                var result = await ui.InputDialogue(inputDialogue);

                return new EntityActionResult(true);
            }), "DESCRIPTION", (session, model) => {
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TestEntity), new CoreLogic.TypeActions.EntityInstanceAction("Crash", WebIcon.Duotone.Bug, async (ui, instance) => {
                throw new Exception("Test Crash");
                return new EntityActionResult(true);
            }), "DESCRIPTION", (session, model) => {
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TestEntity), new CoreLogic.TypeActions.EntityInstanceAction("List", WebIcon.Duotone.Bug, async (ui, instance) => {
                await ui.EntityListing(typeof(TestEntity));
                return new EntityActionResult(true);
            }), "DESCRIPTION", (session, model) => {
                return true;
            });


            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TestEntity), new CoreLogic.TypeActions.EntityInstanceAction("List Child", WebIcon.Duotone.Bug, async (ui, instance) => {
                await ui.EntityListing(typeof(TestChild), instance as BaseEntity);
                return new EntityActionResult(true);
            }), "DESCRIPTION", (session, model) => {
                return true;
            });

            CoreLogic.TypeActions.RegisterInstanceAction(typeof(TestEntity), new CoreLogic.TypeActions.EntityInstanceAction("add 1k records", WebIcon.Duotone.List, async (ui, instance) => {
                int i = 0;
                while (i < 100)
                {
                    ui.Session.Data.Add(new TestEntity() { });
                    i++;
                }
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), "DESCRIPTION", (session, model) => {
                return true;
            });

            CoreLogic.TypeActions.RegisterTypeAction(typeof(TestEntity), new CoreLogic.TypeActions.EntityInstanceAction("wipe records", WebIcon.Duotone.List, async (ui, instance) => {
                ui.Session.Data.Set<TestEntity>().RemoveRange(ui.Session.Data.Set<TestEntity>().Skip(10).ToList());
                ui.Session.SaveChanges();
                return new EntityActionResult(true);
            }), "DESCRIPTION", (session, model) => {
                return true;
            });

        }
    }

}

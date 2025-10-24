using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Adapting.Document.Workflow.Simulation
{
    using Microsoft.Practices.ServiceLocation;
    using Adapting.Core.Contents;
    using Adapting.Core.Tasks;

    public static class SimulationWorkFlow
    {
        private static string CONFIGSIMULATION = @"data\config\Simulation\Resources";
        private static string ROUTE = AppDomain.CurrentDomain.BaseDirectory + CONFIGSIMULATION;

        public static void CreateDirectoryConfigSimulation()
        {
            if (!System.IO.Directory.Exists(ROUTE))
            {
                System.IO.Directory.CreateDirectory(ROUTE);
            }
        }

        public static void CreateBpmnSimulation(string codeWorkFlow)
        {
            var ContentService = ServiceLocator.Current.GetInstance<IContentService>();

            var bpmnFile = ContentService.GetFile(codeWorkFlow + "_BPMN");

            if (bpmnFile != null)
            {
                var file = ContentService.GetFile(bpmnFile.Id);

                var repositoryService = ServiceLocator.Current.GetInstance<IRepositoryService>();
                var rep = repositoryService.GetRepository("Workflow");

                var content = rep.GetContent(file.Path);

                if (System.IO.File.Exists(ROUTE + "/adapting.txt"))
                {
                    System.IO.File.Delete(ROUTE + "/adapting.txt");

                    using (System.IO.FileStream fs = System.IO.File.Create(ROUTE + "/adapting.txt"))
                    {
                        byte[] contentBinary = new byte[content.Length];
                        content.Read(contentBinary, 0, (int)content.Length);

                        fs.Write(contentBinary, 0, contentBinary.Length);
                    }
                }
                else
                {
                    using (System.IO.FileStream fs = System.IO.File.Create(ROUTE + "/adapting.txt"))
                    {
                        byte[] contentBinary = new byte[content.Length];
                        content.Read(contentBinary, 0, (int)content.Length);

                        fs.Write(contentBinary, 0, contentBinary.Length);
                    }
                }
            }
            else
            {
                byte[] byteArray = System.Text.Encoding.ASCII.GetBytes("");
                var stream = new System.IO.MemoryStream(byteArray);

                if (System.IO.File.Exists(ROUTE + "/adapting.txt"))
                {
                    System.IO.File.Delete(ROUTE + "/adapting.txt");

                    using (System.IO.FileStream fs = System.IO.File.Create(ROUTE + "/adapting.txt"))
                    {
                        byte[] contentBinary = new byte[stream.Length];
                        stream.Read(contentBinary, 0, (int)stream.Length);

                        fs.Write(contentBinary, 0, contentBinary.Length);
                    }
                }
                else
                {
                    using (System.IO.FileStream fs = System.IO.File.Create(ROUTE + "/adapting.txt"))
                    {
                        byte[] contentBinary = new byte[stream.Length];
                        stream.Read(contentBinary, 0, (int)stream.Length);

                        fs.Write(contentBinary, 0, contentBinary.Length);
                    }
                }
            }
        }

        public static void CreateJsonSimulation(IList<Core.Application.WorkflowLog> logs)
        {
            var count = 0;
            var json = "{ \"travel\":[";

            var lastTransition = "";

            foreach (var log in logs)
            {
                var arrayTask = " \"tasks\": [";

                var taskService = ServiceLocator.Current.GetInstance<ITaskService>();

                IQueryable<Task> tasks = null;

                if (taskService != null)
                {
                    tasks = taskService.FindAllTasks().Where(x => x.SourceId == log.TargetId && x.SourceState == log.CurrentState);
                }

                if (tasks != null)
                {
                    var countTask = 0;
                    foreach (var task in tasks)
                    {
                        var stateTask = "";
                        stateTask = !task.IsCompleted ? "Pendiente" : "Resuelta";

                        if (countTask > 0) arrayTask += ",";

                        arrayTask += "{ \"id\": \""+ task.Id.ToString() + "\", \"name\": \""+ task.Name.SingleString + " ("+ stateTask + ")\", \"link\":\"/Core/Tasks/Show/"+ task.Id.ToString() + "\", \"img\":\"/Content/Images/tasks.png\" }";

                        countTask++;
                    }
                }

                arrayTask += "]";

                if (lastTransition != log.TransitionName && !string.IsNullOrEmpty(log.TransitionName))
                {
                    var transition = string.IsNullOrEmpty(log.TransitionName) ? "ToStarted" : log.TransitionName;

                    if (count > 0) json += ",";

                    var comment = log.Comments.SingleString
                        .Replace("\r\n", "\\n ")
                        .Replace("\r\n", "\\n ")
                        .Replace("''", "\\n ")
                        .Replace("\"", "\\n ")
                        .Replace(Environment.NewLine, "");
                    comment = System.Text.RegularExpressions.Regex.Replace(comment, @"\r\n?|\n", "\\n ");

                    json += "{ " + string.Format("\"id\": \"{0}\", \"user\": \"{1}\", \"transition\": \"{2}\", \"dateTime\": \"{3}\", {4}, \"comment\": \"{5}\" ", log.CurrentState, log.UserName, transition, log.DateState.ToString(), arrayTask, comment) + " }";

                    count++;

                    lastTransition = log.TransitionName;
                }
            }

            json += "] }";

            if (System.IO.File.Exists(ROUTE + "/travel.json"))
            {
                System.IO.File.Delete(ROUTE + "/travel.json");

                using (System.IO.FileStream fs = System.IO.File.Create(ROUTE + "/travel.json"))
                {
                    byte[] contentBinary = Encoding.UTF8.GetBytes(json);

                    fs.Write(contentBinary, 0, contentBinary.Length);
                }
            }
            else
            {
                using (System.IO.FileStream fs = System.IO.File.Create(ROUTE + "/travel.json"))
                {
                    byte[] contentBinary = Encoding.UTF8.GetBytes(json);

                    fs.Write(contentBinary, 0, contentBinary.Length);
                }
            }

        }
    }
}

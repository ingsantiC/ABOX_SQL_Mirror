namespace Adapting.Network.Scheduler
{
    using System.Collections.Generic;
    using Core.Contents;

    /// <summary>
    /// Está encargada de controlar la ejecución de los procesos de reconstrucción de la cache en segundo plano.
    /// </summary>
    public static class RebuildPermissionsControl
    {
        private static volatile bool active;

        private static volatile bool isAssignPermissions;

        private static volatile IList<StaticContent> contents;

        private static volatile IList<StaticContent> contentsStock;

        private static volatile IList<StaticContent> processedContents;

        private static volatile StaticContent firstContent;

        /// <summary>
        /// Devuelve true si se esta ejecutando un proceso de reconstrucción de la cache de permisos.
        /// </summary>
        /// <returns></returns>
        public static bool IsRunningProccess()
        {
            return active;
        }

        public static int Progress()
        {
            if (contents==null)
            {
                contents = new List<StaticContent>();
            }

            if (contentsStock==null)
            {
                contentsStock=new List<StaticContent>();
            }

            if (processedContents==null)
            {
                processedContents = new List<StaticContent>();
            }

            var total = contents.Count + contentsStock.Count;

            var processed = processedContents.Count;

           

            if (total==0)
            {
                return 100;
            }

            var p = (processed / total) * 100;

            return p;
        }


        public static void Reset()
        {
            if (contents!=null)
            {
                contents.Clear();
            }

            if (processedContents!=null)
            {
                processedContents.Clear();
            }

            active = false;
            
        }

        /// <summary>
        /// Establece el inicio de la ejectución de un proceso de reconstrución de la cache de permisos.
        /// </summary>
        public static void Run()
        {
            if (!IsRunningProccess())
            {
                active = true;
            }
        }

        /// <summary>
        /// Establece el final de la ejectución de un proceso de reconstrución de la cache de permisos.
        /// </summary>
        public static void Stop()
        {
            if (processedContents != null)
            {
                foreach (var content in processedContents)
                {
                    RemoveContentToPendingList(content);
                }
            }

            if (contentsStock != null && contentsStock.Count > 0)
            {
                foreach (var content in contentsStock)
                {
                    AddToContentsList(content);
                }

                contentsStock.Clear();
            }

            active = false;
        }

        /// <summary>
        /// Añade un contenido a la lista de contenidos pendientes de reconstruir la cache
        /// </summary>
        /// <param name="content"></param>
        public static void AddContentToRebuildCacheList(StaticContent content)
        {
            if (IsRunningProccess())
            {
                //Esto se hace para que no se modifique el listado de contendidos a procesar mientras se esta ejecutando el proceso de reconstrucción de la cache de permisos
                if (contentsStock == null)
                {
                    contentsStock = new List<StaticContent>();
                }

                if (!contents.Contains(content) && !contentsStock.Contains(content))
                {
                    contentsStock.Add(content);
                }
            }
            else
            {
                AddToContentsList(content);
            }

        }

        private static void AddToContentsList(StaticContent content)
        {
            if (contents == null)
            {
                contents = new List<StaticContent>();
            }

            if (!contents.Contains(content))
            {
                contents.Add(content);
            }
        }

        /// <summary>
        /// Obtiene la lista de contenidos pendientes de recosntruir la cache de permisos
        /// </summary>
        /// <returns></returns>
        public static IList<StaticContent> PendingContents()
        {
            return contents;
        }

        /// <summary>
        /// Devuelve true en caso de que existan contenidos pendientes de reasignar permisos.
        /// </summary>
        /// <returns></returns>
        public static bool HasPendingContents()
        {
            if (contents == null)
            {
                return false;
            }

            return contents.Count > 0;
        }

        public static void RemoveContentToPendingList(StaticContent staticContent)
        {
            if (contents.Contains(staticContent))
            {
                contents.Remove(staticContent);
            }
        }

        public static void AddContentToProcessedList(StaticContent staticContent)
        {
            if (active)
            {
                if (processedContents == null)
                {
                    processedContents = new List<StaticContent>();
                }

                if (contents.Contains(staticContent))
                {
                    processedContents.Add(staticContent);
                }
            }
        }

        public static void ClearProcessedContents()
        {
            processedContents.Clear();
        }

        public static void SetPermissionsAssignmentProcessIsInExecution(StaticContent content)
        {
            if (!isAssignPermissions)
            {
                isAssignPermissions = true;
                firstContent = content;
            }
        }

        public static void SetPermissionsAssignmentProcessIsFinalized(StaticContent content)
        {
            if (isAssignPermissions && content == firstContent)
            {
                isAssignPermissions = false;
            }
        }

        public static bool IsPermissionsAssignmentProcessRunning()
        {
            return isAssignPermissions;
        }
    }
}

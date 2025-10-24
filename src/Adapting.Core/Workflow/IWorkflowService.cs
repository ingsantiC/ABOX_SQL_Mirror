using System.Linq;
using System.Web;
using NHibernate;

namespace Adapting.Core.Workflow
{
    using System;
    using System.Collections.Generic;
    using System.Security.Principal;
    using System.Web.Mvc;
    using Common.Culture;
    using Common.Interfaces;
    using Application;
    using Contents;
    using Interfaces;

    public interface IWorkflowService : IService
    {
        /// <summary>
        /// Obtienen el histórico de estados de un documento concreto
        /// </summary>
        IQueryable<WorkflowLog> FindWorkflowLogs(StaticContent item);
        IQueryOver<WorkflowLog, WorkflowLog> FindAllWorkflowsLogs();

        WorkflowLog SaveWorkflowLog(WorkflowLog workflowLog);
        
        void DeleteWorkflowLog(WorkflowLog workflowLog);

        Workflow GetWorkflow(CultureString name);
        Workflow GetWorkflow(Guid id);
        Workflow GetWorkflow(string code);
        IEnumerable<Workflow> FindAllWorkflows();
        IEnumerable<Workflow> FindAllWorkflowsAvailableWorkflowsByEntity(string entity);
        IEnumerable<Workflow> FindWorkflowByCodeExceptActual(string code, Guid id);
        Workflow SaveWorkflow(Workflow workflow);
        Workflow UpdateWorkflow(Workflow workflow);
        bool DeleteWorkflow(Guid id);
        bool DeleteWorkflow(string code);
        bool DeleteWorkflow(Workflow workflow);
        IDictionary<string, string> GetAllEntitiesWithWorkflows(Controller controller); 
        string GenerateWorkflowCode();
       
        /// <summary>
        /// Indica si el código del workflow es editable en el alta (nunca en edición)
        /// </summary>        
        bool IsCodeEditable();


        string BpmnToXml(string xmlBpmn, string fileName, out System.Drawing.Image bpmnImage, Workflow item);
        /// <summary>
        /// Obtiene la maquina de estados asociada al elemento
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        XmlStateMachine LoadWorkflow<T>(T item) where T : ITypedNode, IHasWorkflow;

        /// <summary>
        /// Obtiene un listado de las acciones de workflow que puede realizar un item. 
        /// Evalúa si el usuario tiene permiso, si el workflow esta congelado y si se cumple la guarda (si hay).
        /// </summary>
        /// <param name="user"></param>
        /// <param name="item"></param>
        /// <param name="workflowContext">Puede ser nulo si no se precisa información adicional</param>
        /// <returns>Transiciones disponibles</returns>
        IList<TransitionInfo> GetWorkflowTransitions<T>(IPrincipal user, T item, WorkflowContextBase workflowContext) where T : IWorkflableContent;        


        /// <summary>
        /// Ejecuta la transición del workflow indicada
        /// </summary>
        /// <param name="item"></param>
        /// <param name="context"></param>
        /// <returns></returns>
        WorkflowResult ExecuteWorkflow<T>(T item, WorkflowContextBase context) where T : IHasWorkflow, IContent, ITypedNode;

        /// <summary>
        /// Obtiene los posibles estados iniciales de un item
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <returns></returns>
        IList<StateInfo> GetAllPossibleInitialStates<T>(T item) where T : IHasWorkflow, ITypedNode;

        /// <summary>
        /// Obtiene información de todos los estados de un Workflow
        /// </summary>
        /// <param name="workflow"></param>
        /// <returns></returns>
        IList<StateInfo> GetAllStates(Workflow workflow);
        

        /// <summary>
        /// Obtiene información de todos los estados de un Workflow que puede ver un usuario.
        /// </summary>
        /// <param name="workflow"></param>
        /// <param name="user"></param>
        /// <returns></returns>
        IList<StateInfo> GetAllWorkflowStatesByUser(Workflow workflow, IPrincipal user);

        /// <summary>
        /// Obtiene la máquina de estados
        /// </summary>
        /// <param name="workflow"></param>
        /// <returns></returns>
        XmlStateMachine GetStateMachine(Workflow workflow);

        /// <summary>
        /// Establece los permisos de la entidad tras el cambio de estado
        /// </summary>
        /// <param name="stateInfo"></param>
        /// <param name="staticContent"></param>
        void SetWorkflowPermissions(IContent staticContent, StateInfo stateInfo);

        /// <summary>
        /// Obtiene la información de la transición tras la ejecución de la guarda
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="transition">Nombre de la transición</param>
        /// <param name="item"></param>
        /// <param name="workflowContext">Puede ser nulo si no se precisa información adicional</param>
        /// <returns>Inforamción de la transición con resolución de la guarda y mensaje de error (si procede)</returns>
        TransitionInfo GetTransitionWithCheckedGuard<T>(string transition, T item, WorkflowContextBase workflowContext) where T : IWorkflableContent;

        /// <summary>
        /// Valida tanto la estructura como el contenido del xml
        /// </summary>
        /// <param name="workflowPath">Ruta donde se encuentra el xml del workflow a validar</param>
        /// <returns></returns>
        WorkflowResult ValidateXml(string workflowPath);

        /// <summary>
        /// Validación del contenido del xml
        /// </summary>
        /// <param name="workflowPath">Ruta donde se encuentra el xml del workflow a validar</param>        
        /// <returns></returns>     
        WorkflowResult ValidateXmlContent(string workflowPath);

        /// <summary>
        /// Acciones a ejecutar al crear un elemento workfable
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="item"></param>
        /// <param name="context"></param>
        /// <returns>Estado del workflow del nuevo item</returns>        
        WorkflowResult OnCreateItemWithWorkflow<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow;

        /// <summary>
        /// Valida que el estado del item actual es un estado válido. Si no le pasamos el workflow calcula a cual pertenece.
        /// </summary>                
        bool IsValidState<T>(T item) where T : StaticContent, IHasWorkflow, ITypedNode;
        bool IsValidState<T>(T item, XmlStateMachine workflow) where T : StaticContent, IHasWorkflow, ITypedNode;

        /// <summary>
        /// Obtiene la palabra clave especificada
        /// </summary>
        /// <param name="context"></param>
        /// <param name="keyword">Palabra clave. Todas las palabras clave deben ir entre corchetes (ejem: "[CurrentDate]")</param>
        /// <returns></returns>
        WorkflowKeyword GetWorkflowKeyword(WorkflowContextBase context, string keyword);

        /// <summary>
        /// Obtiene todas las palabras clave del workflow disponibles en abox
        /// </summary>
        /// <returns></returns>
        IEnumerable<IWorkflowKeyword> FindAllWorkflowKeywords();

        /// <summary>
        /// Determina si el string proporcionado es una palabra clave registrada en el workflow
        /// </summary>
        /// <param name="keyword"></param>
        /// <returns></returns>
        bool IsWorkflowKeyword(string keyword);

        /// <summary>
        /// Guarda la imagen de un workflow.
        /// </summary>
        /// <param name="item">Workflow al que se le guardara la imagen</param>
        /// <param name="fileStream">Imagen a guardar</param>
        /// <param name="suffix">Sufijo para guardar</param>
        /// <returns></returns>
        void SaveImage(Workflow item, HttpPostedFileBase fileStream, string suffix);

        /// <summary>
        /// Guarda la imagen de un workflow.
        /// </summary>
        /// <param name="item">Workflow al que se le guardara la imagen</param>
        /// <param name="fileStream">Imagen a guardar</param>
        /// <param name="suffix">Sufijo para guardar</param>
        /// <param name="id">Id para el nombre del fichero</param>
        /// <param name="code">Codigo para el nombre del fichero</param>
        /// <returns></returns>
        void SaveImage(Workflow item, HttpPostedFileBase fileStream, string suffix, string id, string code);

        /// <summary>
        /// Obtiene las transiciones existentes
        /// </summary>
        /// <param name="content">Contenido al que se le aplicará el workflow</param>
        /// <param name="suffixOfTransition">.F o .B según corresponda</param>
        /// <param name="user">Usuario que ejecuta el workflow</param>
        /// <returns>Transiciones existentes</returns>
        List<TransitionInfo> GetForwardOrBacKTransitionInfos(StaticContent content, string suffixOfTransition, IPrincipal user);

        /// <summary>
        /// Avanza o retrocede un estado del contenido indicado
        /// </summary>
        /// <param name="content">Contenido al que se le aplicará el workflow</param>
        /// <param name="suffixOfTransition">.F o .B según corresponda</param>
        /// <param name="user">Usuario que ejecuta el workflow</param>
        /// <returns>Workflowresult con 4 posibles valores:
        /// Sin transiciones a ejecutar: IsSuccess = False y Message: "",
        /// Con transiciones pero ninguna cumple las guardas: IsSuccess = False y Message: Mensaje de la primera guarda fallida
        /// Transición ejecutada con errores: IsSuccess = True y Message: Mensaje de error de la transición 
        /// Transición ejecutada sin errores: IsSuccess = True y Message: "StateOrigen-" + nuevo estado del contenido</returns>
        WorkflowResult ExecuteGoForwardOrBacKToState(StaticContent content, string suffixOfTransition, IPrincipal user);

        /// <summary>
        /// Avanza o retrocede un estado del contenido indicado sin Validar permisos de ususario
        /// </summary>
        /// <param name="content">Contenido al que se le aplicará el workflow</param>
        /// <param name="suffixOfTransition">.F o .B según corresponda</param>
        /// <param name="user">Usuario que ejecuta el workflow</param>
        /// <returns>Workflowresult con 4 posibles valores:
        /// Sin transiciones a ejecutar: IsSuccess = False y Message: "",
        /// Con transiciones pero ninguna cumple las guardas: IsSuccess = False y Message: Mensaje de la primera guarda fallida
        /// Transición ejecutada con errores: IsSuccess = True y Message: Mensaje de error de la transición 
        /// Transición ejecutada sin errores: IsSuccess = True y Message: "StateOrigen-" + nuevo estado del contenido</returns>
        WorkflowResult ExecuteGoForwardOrBacKToStateWithoutValidatingPermission(StaticContent content, string suffixOfTransition, IPrincipal user);

        WorkflowResult ValidateTransitionsContent(StaticContent content, string suffixOfTransition, IPrincipal user);

        WorkflowResult ExecuteGoForwardOrBacKToStateMasive(StaticContent origen, string suffixOfTransition, IPrincipal userm, string massiveUser);

        WorkflowResult OnCreateItemWithWorkflowMassive<T>(T item, WorkflowContextBase context) where T : IContent, ITypedNode, IHasWorkflow;
    }
}

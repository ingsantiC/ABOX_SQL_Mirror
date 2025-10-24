using System;
using System.Collections.Generic;

namespace Adapting.Common.Interfaces
{
    /// <summary>
    /// Interfaz que deben implementar todos los generadores de códigos de abox.
    /// </summary>
    public interface ICodeGenerator
    {
        /// <summary>
        /// Genera el código de la entidad indicada en el contexto.
        /// </summary>
        /// <param name="context">Contexto con la información necesaria para generar el código</param>
        /// <param name="commit">Indica si el código es definitivo y se pueden hacer acciones en BD</param>
        /// <returns>Código generado</returns>
        string Generate(ICodeGenerationContext context, bool commit);

        /// <summary>
        /// Genera el código de la entidad indicada en el contexto.
        /// </summary>
        /// <param name="context">Contexto con la información necesaria para generar el código</param>
        /// <returns>Código generado</returns>
        string Generate(ICodeGenerationContext context);

        /// <summary>
        /// Indica si el código será editable por el usuario, tanto en el alta como en la edición
        /// </summary>        
        bool IsEditable();

        List<string> GenerateMultiple(int count, ICodeGenerationContext context, bool commit = true);

        Tuple<int, int> GetEvaluatorForMultiple(string Entity, string Class, string Mode, int Increment);
        bool SetEvaluatorMultiple(string Entity, string Class, string Mode, string Id, int Last, int New);
    }
}

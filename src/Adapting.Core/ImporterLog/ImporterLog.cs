using System;
using System.Collections.Generic;
using System.Linq;

namespace Adapting.Core.ImporterLog
{
    using Common;
    public class ImporterLog : PersistentObjectWithTypedId<Guid>
    {
        /// <summary>
        /// Obtiene o establece el codigo del usuario
        /// </summary>

        public virtual string CodeUser { get; set; }

        /// <summary>
        /// Obtiene o establece el la fecha y  hora de importacion.
        /// </summary>
        public virtual DateTime DateModified { get; set; }

        /// <summary>
        /// Obtiene o establece el la fecha y  hora de importacion.
        /// </summary>
        public virtual DateTime DateCreated { get; set; }
        /// <summary>
        /// Obtiene o establece el numero minimo de items de importacion.
        /// </summary>
        public virtual int NumeroMin { get; set; }
        /// <summary>
        /// Obtiene o establece el año de importacion de importacion.
        /// </summary>
        public virtual int Year { get; set; }
        /// <summary>
        /// Obtiene o establece el numero minimo de items de importacion.
        /// </summary>
        public virtual int NumeroMax { get; set; }


        /// <summary>
        /// Obtiene o establece el la fecha y  hora de importacion.
        /// </summary>
        public virtual int StateImport { get; set; }

        /// <summary>
        /// Obtiene o establece el Id de Importacionn.
        /// </summary>
        public virtual string ImportId { get; set; }
        /// <summary>
        /// Obtiene o establece la dependencia de la importacion.
        /// </summary>
        public virtual string Dependency { get; set; }
        /// <summary>
        /// Obtiene o establece la clase en la importacion.
        /// </summary>
        public virtual string Class { get; set; }
        /// <summary>
        /// Obtiene o establece la cantidad solicitada en la importacion.
        /// </summary>
        public virtual int Solicited { get; set; }
        public virtual List<int> GetConsecutive { 
            get 
            { 
                return this.GetConsecutives(); 
            } 
        }
        public virtual List<string> GetCodes
        {
            get
            {
                return this.GetCode();
            }
        }
        public virtual string Consecutive { get; set; }
        private List<string> GetCode()
        {
            List<string> vs = new List<string>();
            var digits = string.Empty;
            if (string.IsNullOrEmpty(this.Consecutive))
            {
                for (var i = this.NumeroMin; i < this.NumeroMax; i++)
                {
                    var diference = 6 - i.ToString().Length;
                    if (diference != 0)
                    {
                        for (var j = 0; j < diference; j++)
                        {
                            digits += "0";
                        }
                    }
                    if (string.IsNullOrEmpty(this.Year.ToString()) || this.Year==0)
                    {
                        vs.Add($"{DateTime.Now.ToString("yyyy")}{this.Dependency}{digits}{i}{this.Class}");
                    }
                    else
                    {
                        vs.Add($"{this.Year}{this.Dependency}{digits}{i}{this.Class}");
                    }
                    digits = string.Empty;
                }
            }
            else
            {
                List<int> numbers = new List<int>();
                var Split = this.Consecutive.Split(',');
                foreach (var x in Split)
                {
                    if (x.Contains('-'))
                    {
                        var separate = x.Split('-');
                        for (var i = int.Parse(separate[0]); i <= int.Parse(separate[1]); i++)
                        {
                            numbers.Add(i);
                        }
                    }
                    else
                    {
                        numbers.Add(int.Parse(x));
                    }
                }
                foreach (var i in numbers)
                {
                    var diference = 6 - i.ToString().Length;
                    if (diference != 0)
                    {
                        for (var j = 0; j < diference; j++)
                        {
                            digits += "0";
                        }
                    }
                    if (this.Year == 0)
                    {
                        vs.Add($"{DateTime.Now.ToString("yyyy")}{this.Dependency}{digits}{i}{this.Class}");
                    }
                    else
                    {
                        vs.Add($"{this.Year}{this.Dependency}{digits}{i}{this.Class}");
                    }
                    digits = string.Empty;
                }
            }
            return vs;
        } 
        private List<int> GetConsecutives()
        {
            List<int> numbers = new List<int>();
            if (!string.IsNullOrEmpty(this.Consecutive))
            {
                var Split = this.Consecutive.Split(',');
                foreach (var x in Split)
                {
                    if (x.Contains('-'))
                    {
                        var separate = x.Split('-');
                        for (var i = int.Parse(separate[0]); i <= int.Parse(separate[1]); i++)
                        {
                            numbers.Add(i);
                        }
                    }
                    else
                    {
                        numbers.Add(int.Parse(x));
                    }
                }
            }
            return numbers;
        }
    }
    public enum StateImport
    {
        Generate,
        Downloads,
        Validate,
        Executed,
        Completed,
        Failed
    }
}

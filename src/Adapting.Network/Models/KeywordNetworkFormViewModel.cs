namespace Adapting.Network.Models
{
    using System.Web.Mvc;
    using Core.Web.Models;
    using Domain;
    using System;
    using Microsoft.Practices.ServiceLocation;
    using Services;
    using Adapting.Core.Contents;
    using Adapting.Core.Membership;

    public class KeywordNetworkFormViewModel : FormViewModel<KeywordNetwork, Guid>
    {
        public string[] Cultures { get; set; }
        
        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(KeywordNetwork item)
        {
            item.Name = Item.Name;            
            item.Definition = Item.Definition;
            item.Word = Item.Word;
            item.Code = Item.Code;
            item.EntityTypeFilter = Item.EntityTypeFilter;
        }


        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            if (IsNew())
            {
                var TaksService = ServiceLocator.Current.GetInstance<IKeywordNetworkService>();

                // Validamos que no exista el código
                var cont = 1;
                var code = Item.Code;
                while (TaksService.GetKeyword(code) != null && cont < 10)
                {
                    cont++;

                    code = string.Format("{0}_{1}", Item.Code, cont);
                }

                Item.Code = cont == 10
                    ? Guid.NewGuid().ToString()
                    : code;
            }
        }
    }
}

namespace Adapting.News.Models
{
    using System.Web.Mvc;
    using System.Web.Routing;
    using Common.Validation;
    using Core.Web.Extensions;
    using Core.Web.Models;
    using Domain;
    using System;

    public class EventFormViewModel : FormViewModel<Event, Guid>
    {
        public Article Article { get; set; }
        public string[] Cultures { get; set; }

        public override bool IsNew()
        {
            return this.Id == Guid.Empty;
        }

        public override void UpdateItem(Event item)
        {
            item.Contact = Item.Contact;
            item.Email = Item.Email;
            item.StartDate = Item.StartDate;
            item.EndDate = Item.EndDate;
            item.Location = Item.Location;
            item.Schedule = Item.Schedule;
            item.Code = Item.Code;
            item.Article = Item.Article;
            item.Title = Item.Title;
            item.Description = Item.Description;
        }

        public override RouteValueDictionary GetListRouteValues()
        {
            return new RouteValueDictionary { { "itemId", this.Item.Article.Id } };
        }

        public override void Validate(Controller controller)
        {
            base.Validate(controller);

            if (string.IsNullOrEmpty(Item.Code))
            {
                controller.ModelState.AddModelError("Code", controller.S("NoCode", "Messages"));
            }
            
            if (!string.IsNullOrEmpty(Item.Email) && !ValidationHelpers.IsEmail(Item.Email))
            {
                controller.ModelState.AddModelError("Email", controller.S("NoValidEmail"));
            }

            if (Item.StartDate>Item.EndDate)
            {
                controller.ModelState.AddModelError("startDate", controller.S("DateStartLessThanDateEnd","Messages"));
            }
        }
    }
}

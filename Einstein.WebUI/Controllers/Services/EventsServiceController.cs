using Einstein.Domain.Entities;
using Einstein.Domain.Services;
using Einstein.WebUI.Models;
using Kendo.Mvc.Extensions;
using Kendo.Mvc.UI;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Einstein.WebUI.Controllers.Services
{
    public class EventsServiceController : Controller
    {
        private EventsService eventsService;
        
        public EventsServiceController(IRepository repository)
        {
            eventsService = new EventsService(repository);
        }

        public virtual JsonResult Read([DataSourceRequest] DataSourceRequest request)
        {

            return Json(eventsService.GetAll().ToDataSourceResult(request));
        }
        public virtual JsonResult ReadAvailableEvents([DataSourceRequest] DataSourceRequest request)
        {

            return Json(eventsService.GetAll().ToDataSourceResult(request));
        }


        public virtual JsonResult Destroy([DataSourceRequest] DataSourceRequest request, EventViewModel appointment)
        {
           
                try
                {
                    eventsService.Delete(appointment, ModelState);
                }
                catch 
                {
                    ModelState.AddModelError("error", "Не удалось удалить мероприятие.");
                }
            

            return Json(new[] { appointment }.ToDataSourceResult(request, ModelState));
        }

        public virtual JsonResult Create([DataSourceRequest] DataSourceRequest request, EventViewModel appointment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    eventsService.Insert(appointment, ModelState);
                }
                catch 
                {
                    ModelState.AddModelError("error", "Не удалось создать мероприятие.");
                }
            }
    

            return Json(new[] { appointment }.ToDataSourceResult(request, ModelState));
        }
       
        public virtual JsonResult Update([DataSourceRequest] DataSourceRequest request, EventViewModel appointment)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    eventsService.Update(appointment, ModelState);
                }
                catch 
                {
                    ModelState.AddModelError("error", "Не удалось обновить мероприятие.");
                }
        }


            return Json(new[] { appointment }.ToDataSourceResult(request, ModelState));
        }



        public JsonResult SaveCategory(CategoryViewModel category)
        {

            try
            {
                eventsService.AddUpdateCategory(category, ModelState);
                if (ModelState.IsValid)
                {
                    return Json(new { message = "OK", result = category }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { message = "errors", errors = "Ошибка: "}, JsonRequestBehavior.AllowGet);
                }
            }
            catch (Exception ex)
            {
                return Json(new { message = "errors", errors = "Ошибка: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
           
        }

        public JsonResult DropDownListCategories(string text)
        {
            var categories= eventsService.GetCategories();
            return Json(categories, JsonRequestBehavior.AllowGet);
        }

       

        protected override void Dispose(bool disposing)
        {
            eventsService.Dispose();
            base.Dispose(disposing);
        }


    }
}
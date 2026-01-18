using AdminCylsys.DAL;
using AdminCylsys.Interface;
using AdminCylsys.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;

namespace AdminCylsys.Controllers
{
    public class DemoController : Controller
    {
        // GET: Demo
        DemoInterface IDemo = new DemoClass();
        public ActionResult Index()
        {
            List<DemoModel> result = IDemo.getDemoList();
            return View(result);
        }

        public ActionResult GetDemoById(int id)
        {
            var country = IDemo.GetCountryList();
            ViewBag.country = new SelectList(country, "country_id", "country_name");
            // Retrieve the AttendByOptions from web.config and split into a list
            var attendByOptions = ConfigurationManager.AppSettings["AttendByOptions"];
            var optionsList = attendByOptions?.Split(',').ToList();

            // Pass the list to the view
            ViewBag.AttendByOptions = new SelectList(optionsList);

            var result = IDemo.GetDemoReqById(id);
            return View(result);
        }

        public JsonResult UpdateDemo(DemoModel demoModel)
        {
            return Json(IDemo.UpdateDemoEnq(demoModel));
            //return Json(demoModel);
        }

        public JsonResult DeleteDemo(int demoId)
        {
            var result = IDemo.DeleteDemo(demoId);
            return Json(result);
        }

    }
}
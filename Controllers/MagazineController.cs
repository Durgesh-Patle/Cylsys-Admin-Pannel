using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using AdminCylsys.DAL;
using AdminCylsys.Interface;
using AdminCylsys.Models;

namespace AdminCylsys.Controllers
{
    public class MagazineController : Controller
    {
        IMagazine objMagazine = new DALMagazine(); 

        // GET: Magazine
        public ActionResult Index()
        {
            return View();
        }
        public ActionResult GetMagazine()
        {
            var res = objMagazine.GetActiveMagazines();
            return View(res);
        }
        [HttpPost]
        public JsonResult AddTittleMagazine(MagazineModel model)
        {
            var res=objMagazine.addTittleMagazine(model);
            return Json(res);
        }

        [HttpGet]
        public ActionResult Unsubscribe(int id)
        {
            var res = objMagazine.UnsubscribeMagazine(id); 
            return RedirectToAction("GetMagazine");
        }

    }
}
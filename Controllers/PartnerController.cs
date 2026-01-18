using AdminCylsys.DAL;
using AdminCylsys.Interface;
using AdminCylsys.Models;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Web.Mvc;

namespace AdminCylsys.Controllers
{
    public class PartnerController : Controller
    {
        // GET: Partner

        PartnerInterface Ipartner = new DalPartner();
        public ActionResult Index()
        {
            List<PartnerModel> result = Ipartner.PartnerList();
            return View(result);
        }


        public ActionResult AddPartner()
        {
            var org = Ipartner.GetOrganizationList();
            ViewBag.orga = new SelectList(org, "id", "organization_type");
            return View();
        }

        [HttpPost]
        public JsonResult savepartner(PartnerModel pm)
        {
            var res = Ipartner.AddPartner(pm);

            return Json(res);
        }
        [HttpGet]
        public JsonResult OrgList()
        {
            List<OrganizationList> org = Ipartner.GetOrganizationList();
            return Json(org, JsonRequestBehavior.AllowGet);
        }


        [HttpGet]
        public JsonResult partnerList()
        {
            List<PartnerModel> result = Ipartner.PartnerList();
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        public JsonResult DisablePartner(int id, bool Active)
        {
            var result = Ipartner.DisablePartner(id, Active);
            return Json(result);
        }

        public ActionResult GetPartnerById(int id)
        {
            var org = Ipartner.GetOrganizationList();
            ViewBag.orga = new SelectList(org, "id", "organization_type");
            // Retrieve the AttendByOptions from web.config and split into a list
            var attendByOptions = ConfigurationManager.AppSettings["AttendByOptions"];
            var optionsList = attendByOptions?.Split(',').ToList();

            // Pass the list to the view
            ViewBag.AttendByOptions = new SelectList(optionsList);
            var result = Ipartner.GetPartnerById(id);

            return View(result);
        }

        public JsonResult UpdatePartner(PartnerModel pm)
        {
            return Json(Ipartner.UpdatePartner(pm));
            //return Json(user);
        }



    }
}
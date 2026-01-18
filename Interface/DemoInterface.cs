using AdminCylsys.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AdminCylsys.Interface
{
    interface DemoInterface
    {
        List<DemoModel> getDemoList();
        ResponseModel DeleteDemo(int demoId);
        List<countrylist> GetCountryList();
        DemoModel GetDemoReqById(int id);
        ResponseModel UpdateDemoEnq(DemoModel demoModel);
    }
}

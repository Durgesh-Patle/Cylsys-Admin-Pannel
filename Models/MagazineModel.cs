using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace AdminCylsys.Models
{
    public class MagazineModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        //public string Last_Name { get; set; }
        public string Mobile_Number { get; set; }
        public string Email { get; set; }
        public string Remark { get; set; }
        public DateTime CreateDate { get; set; }
        public string CreatedBy { get; set; }
        public bool MegzineStatus { get; set; }

    }
}

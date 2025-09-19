using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace DA_LTW_DATPHONGKHACHSAN.Models
{
    public class DonDatViewModel
    {
        public string ID_BOOKING { get; set; }
        public DateTime? CHECK_IN_DATE { get; set; }
        public DateTime? CHECK_OUT_DATE { get; set; }
        public double? TONGCONGGIA { get; set; }
        public string ID_LOAIPHONG { get; set; }
        public string ID_ROOMS { get; set; }
        public string ID_HOTEL { get; set; }
    }
}
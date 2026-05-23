using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DbMid
{
    internal class Vendor
    {
        public int vendor_id { get; set; }
        public string vendor_name { get; set; }
        public string contact {  get; set; }
        public string service_type { get; set; }

        public Vendor() { }
        public Vendor(int vendor_id, string vendor_name, string contact, string service_type)
        {
            this.vendor_id = vendor_id;
            this.vendor_name = vendor_name;
            this.contact = contact;
            this.service_type = service_type;
        }

        public void AddVendor()
        {
            string query = $"INSERT INTO vendors  VALUES ('{vendor_id}', '{vendor_name}', '{contact}','{service_type}')";
            DatabaseHelper.Instance.Update(query);
        }
        public void EditVendor()
        {
            string query = $"UPDATE vendors SET  vendor_name= '{vendor_name}', contact='{contact}',service_type='{service_type}' WHERE vendor_id= '{vendor_id}'";
            DatabaseHelper.Instance.Update(query);
        }

        public static void DeleteVendor(int vendorid)
        {
            string query = $"DELETE FROM vendors WHERE vendor_id = '{vendorid}'";
            DatabaseHelper.Instance.Update(query);
        }
    }
}

using AdminCylsys.Interface;
using AdminCylsys.Models;
using Antlr.Runtime;
using MySqlConnector;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;

namespace AdminCylsys.DAL
{

    public class DemoClass : DemoInterface

    {

        MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());

        public List<DemoModel> getDemoList()
        {
            ResponseModel res = new ResponseModel();
            List<DemoModel> result = new List<DemoModel>();
            con.Open();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("Cylsys_Sp_Get_DemoReq_Enq", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    // cmd.Parameters.AddWithValue("@client_id", id);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            DemoModel u = new DemoModel();
                            u.demo_id = string.IsNullOrEmpty(reader["demo_id"].ToString()) ? 0 : Convert.ToInt32(reader["demo_id"]);
                            u.user_name = string.IsNullOrWhiteSpace(reader["user_name"].ToString()) ? "" : reader["user_name"].ToString();
                            u.application_id = string.IsNullOrWhiteSpace(reader["application_id"].ToString()) ? "" : reader["application_id"].ToString();
                            u.email_id = string.IsNullOrWhiteSpace(reader["email_id"].ToString()) ? "" : reader["email_id"].ToString();
                            u.mobile_no = string.IsNullOrWhiteSpace(reader["mobile_no"].ToString()) ? "" : reader["mobile_no"].ToString();
                            u.details = string.IsNullOrWhiteSpace(reader["details"].ToString()) ? "" : reader["details"].ToString();
                            u.country_id = string.IsNullOrWhiteSpace(reader["country_id"].ToString()) ? "" : reader["country_id"].ToString();
                            u.created_date = string.IsNullOrWhiteSpace(reader["created_date"].ToString()) ? Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")) : Convert.ToDateTime(reader["created_date"]);
                            //  u.Active = (Boolean)reader["Active"];
                            result.Add(u);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Error!!!";
                Helper.WriteLog("The error while getting Demo List is:" + ex);
            }
            finally
            {
                con.Close();
            }
            return result;
        }


        public ResponseModel DeleteDemo(int demoId)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand("Cylsys_Sp_DeleteDemoData", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_demo_id", demoId);
                    var affectedRows = cmd.ExecuteNonQuery();
                    if (affectedRows > 0)
                    {
                        res.status = true;
                        res.Message = "Data deleted successfully";
                    }
                    else
                    {
                        res.status = false;
                        res.Message = "Data not found or error occurred during deletion";
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Error during Demo deletion";
                Helper.WriteLog("The error while deleting Demo is: " + ex);
            }
            finally
            {
                con.Close();
            }
            return res;
        }


        public List<countrylist> GetCountryList()
        {
            List<countrylist> location = new List<countrylist>();
            ResponseModel res = new ResponseModel();

            con.Open();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("select country_id, country_name from tbl_country", con))
                {
                    cmd.CommandType = CommandType.Text;
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            countrylist u = new countrylist();
                            u.country_name = string.IsNullOrWhiteSpace(reader["country_name"].ToString()) ? "" : reader["country_name"].ToString();
                            u.country_id = string.IsNullOrEmpty(reader["country_id"].ToString()) ? 0 : Convert.ToInt32(reader["country_id"]);
                            location.Add(u);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Error!!!";
                Helper.WriteLog("The error while getting ContryList is:" + ex);
            }
            finally
            {
                con.Close();
            }
            return location;
        }


        public DemoModel GetDemoReqById(int id)
        {
            DemoModel demo = new DemoModel();
            ResponseModel res = new ResponseModel();


            con.Open();
            try
            {
                using (MySqlCommand cmd = new MySqlCommand("Cylsys_Sp_GetDemo_Req_byId", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_demo_id", id);
                    MySqlDataReader reader = cmd.ExecuteReader();
                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            demo.demo_id = string.IsNullOrEmpty(reader["demo_id"].ToString()) ? 0 : Convert.ToInt32(reader["demo_id"]);
                            demo.user_name = string.IsNullOrWhiteSpace(reader["user_name"].ToString()) ? "" : reader["user_name"].ToString();
                            demo.application_id = string.IsNullOrWhiteSpace(reader["application_id"].ToString()) ? "" : reader["application_id"].ToString();
                            demo.email_id = string.IsNullOrWhiteSpace(reader["email_id"].ToString()) ? "" : reader["email_id"].ToString();
                            demo.mobile_no = string.IsNullOrWhiteSpace(reader["mobile_no"].ToString()) ? "" : reader["mobile_no"].ToString();
                            demo.country_id = string.IsNullOrWhiteSpace(reader["country_id"].ToString()) ? "" : reader["country_id"].ToString();
                            demo.details = string.IsNullOrWhiteSpace(reader["details"].ToString()) ? "" : reader["details"].ToString();
                            demo.created_date = string.IsNullOrWhiteSpace(reader["created_date"].ToString()) ? Convert.ToDateTime(DateTime.Now.ToString("yyyy-MM-dd")) : Convert.ToDateTime(reader["created_date"]);
                            demo.attend = string.IsNullOrWhiteSpace(reader["attend"].ToString()) ? "" : reader["attend"].ToString();
                            demo.attend_by = string.IsNullOrWhiteSpace(reader["attend_by"].ToString()) ? "" : reader["attend_by"].ToString();

                        }
                    }
                }

            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Errorr!!!";
                Helper.WriteLog("The error while getting Demo Request by Id is:" + ex);
            }
            finally
            {
                con.Close();
            }

            return demo;

        }


        public ResponseModel UpdateDemoEnq(DemoModel demoModel)
        {
            ResponseModel res = new ResponseModel();

            try
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand("Cylsys_Sp_Update_Demo_req", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.Parameters.AddWithValue("@p_demo_id", demoModel.demo_id);
                    cmd.Parameters.AddWithValue("@p_user_name", demoModel.user_name ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_email_id", demoModel.email_id ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_application_id", demoModel.application_id ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_mobile_no", demoModel.mobile_no ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_country_id", demoModel.country_id ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_details", demoModel.details ?? (object)DBNull.Value);
                   
                    cmd.Parameters.AddWithValue("@p_updated_date", DateTime.Now);
                    cmd.Parameters.AddWithValue("@p_attend", demoModel.attend ?? (object)DBNull.Value);
                    cmd.Parameters.AddWithValue("@p_attend_by", demoModel.attend_by ?? (object)DBNull.Value);


                    var Id = cmd.ExecuteNonQuery();

                    if (Id > 0)
                    {
                        res.status = true;
                        res.Message = "Data Updated Successfully!!";
                    }
                    else
                    {
                        res.status = false;
                        res.Message = "Oops!! Error Occurred!!";
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Error!!!";
                Helper.WriteLog("The error while Updating Demo Req Enq is:" + ex);
            }
            finally
            {
                con.Close();
            }

            return res;
        }



    }
}
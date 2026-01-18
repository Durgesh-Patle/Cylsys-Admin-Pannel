using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.IO;
using System.Net;
using System.Net.Mail;
using AdminCylsys.Interface;
using AdminCylsys.Models;
using MySqlConnector;

namespace AdminCylsys.DAL
{
    public class DALMagazine : IMagazine
    {
        MySqlConnection con = new MySqlConnection(ConfigurationManager.ConnectionStrings["con"].ToString());
        string EmailPath = ConfigurationManager.AppSettings["EmailTemplate"].ToString();

        public ResponseModel addTittleMagazine(MagazineModel model)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand("sp_insert_magazine", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@p_first_name",model.Name);
                    //cmd.Parameters.AddWithValue("@p_last_name", model.Last_Name);
                    cmd.Parameters.AddWithValue("@p_mobile_no", model.Mobile_Number);
                    cmd.Parameters.AddWithValue("@p_email_address", model.Email);
                    cmd.Parameters.AddWithValue("@p_remark", model.Remark);
                    cmd.Parameters.AddWithValue("@p_createdby", null);

                    MySqlParameter outIdParam = new MySqlParameter("@p_id", MySqlDbType.Int32);
                    outIdParam.Direction = ParameterDirection.Output;
                    cmd.Parameters.Add(outIdParam);

                    cmd.ExecuteNonQuery();

                    int insertedId = (int)(outIdParam.Value ?? 0);

                    if (insertedId > 0)
                    {
                        SendEmail(model,true);
                        res.status = true;
                        res.Message = "Thanks for subscribing to the CYLSYS Magazine. We will keep you updated.";
                    }
                    else
                    {
                        res.status = false;
                        res.Message = "Oops!! Error Occurred!!";
                        Helper.WriteLog("Oops!! Error Occurred!");
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Error!!!";
                Helper.WriteLog("The error for Add announcement is:" + ex);
            }
            finally
            {
                con.Close();
            }

            return res;
        }

        public List<MagazineModel> GetActiveMagazines()
        {
            List<MagazineModel> magazines = new List<MagazineModel>();

            try
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand("sp_get_magazines", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    using (MySqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            MagazineModel mag = new MagazineModel
                            {
                                Id = reader.GetInt32("id"),
                                Name = reader.GetString("first_name"),
                                //Last_Name = reader.GetString("last_name"),
                                Mobile_Number = reader.GetString("mobile_no"),
                                Email = reader.GetString("email_address"),
                                Remark = reader.IsDBNull(reader.GetOrdinal("remark")) ? null : reader.GetString("remark"),
                                CreateDate = reader.GetDateTime("createdate"),
                                //MegzineStatus = Convert.ToBoolean(reader["isMegzineStatus"]),
                                //UnsubscribeDate = reader["unsubscribeDate"] == DBNull.Value ? (DateTime?)null : Convert.ToDateTime(reader["unsubscribeDate"])
                            };
                            magazines.Add(mag);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Helper.WriteLog("Error in GetActiveMagazines: " + ex.Message);
            }
            finally
            {
                con.Close();
            }

            return magazines;
        }

        public ResponseModel UnsubscribeMagazine(int id)
        {
            ResponseModel res = new ResponseModel();
            try
            {
                con.Open();
                using (MySqlCommand cmd = new MySqlCommand("sp_UnsubscribeMagazine", con))
                {
                    cmd.CommandType = CommandType.StoredProcedure;

                    cmd.Parameters.AddWithValue("@magId", id);
                    cmd.Parameters.AddWithValue("@unSubDate", DateTime.UtcNow);

                    int rowsAffected = cmd.ExecuteNonQuery();

                    if (rowsAffected > 0)
                    {
                        res.status = true;
                        res.Message = "Magazine unsubscribed successfully.";
                    }
                    else
                    {
                        res.status = false;
                        res.Message = "No record found with the given ID.";
                    }
                }
            }
            catch (Exception ex)
            {
                res.status = false;
                res.Message = "Error: " + ex.Message;
            }
            finally
            {
                con.Close();
            }
            return res;
        }

        private bool SendEmail(MagazineModel model, bool isRequester)
        {
            string sendMail = ConfigurationManager.AppSettings["ReachUsEmail"].ToString();
            string Password = ConfigurationManager.AppSettings["ReachUsPassword"].ToString();

            try
            {
                //string templatePath = "D:/CylsysProjects/AdminCylsys/EmailTemplate/magzine.html";
                string templatePath =EmailPath+ "magzine.html";

                string emailBody;

                // Load the appropriate HTML template based on the recipient
                using (StreamReader reader = new StreamReader(templatePath))
                {
                    emailBody = reader.ReadToEnd();
                }

                // Replace placeholders in the template with actual values
                emailBody = emailBody.Replace("{name}", model.Name);
                //emailBody = emailBody.Replace("{name}", model.First_Name + " " + model.Last_Name);
                emailBody = emailBody.Replace("{email}", model.Email);
                emailBody = emailBody.Replace("{phoneNo}", model.Mobile_Number);
                
                MailMessage msg = new MailMessage();
                SmtpClient smtp = new SmtpClient();

                msg.From = new MailAddress(sendMail);
                //msg.To.Add("Durgesh.Patle@Cylsys.com"); // Set the recipient email
                msg.To.Add(model.Email); 

                if (isRequester)
                {
                    //string ccEmail = ConfigurationManager..["ToEmail"].ToString();
                    //msg.CC.Add("Durgesh.Patle@Cylsys.com");
                    //msg.CC.Add(" ");               // for cc

                    msg.Subject = "Welcome to the Future of Tech - You're Officially Subscribed !"; // Subject for requester
                    //msg.Subject = "Thank You for Subscribing to the CYLSYS Digital Magazine!!"; // Subject for requester
                }
                else
                {
                    msg.Subject = "Request For Enquiry"; // Subject for configured email
                }

                // Set the HTML template as the email body
                msg.Body = emailBody;
                msg.IsBodyHtml = true;

                smtp.Host = "smtp-mail.outlook.com";
                smtp.Port = 587;
                smtp.EnableSsl = true;
                smtp.UseDefaultCredentials = false;
                smtp.Credentials = new NetworkCredential(sendMail, Password);
                smtp.DeliveryMethod = SmtpDeliveryMethod.Network;

                smtp.Send(msg);

                return true;
            }
            catch (Exception ex)
            {
                Helper.WriteLog("Error occurred while sending email: " + ex);
                return false;
            }
        }

    }
}
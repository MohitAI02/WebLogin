using System.Collections.Generic;

namespace weblogin.Models
{
    public static class UserStore
    {
        public static List<userModel> Users = new List<userModel>
        {
            new userModel
            {
                Id = 1,
                Name = "Mohit Malviya",
                username = "mohitmalviya",
                Email = "mohit@gmail.com",
                password = "mohit@123",
                
            },

            new userModel   
            {
                Id = 2,
                Name = "Rahul Sharma",
                username = "rahulsharma",
                Email = "rahul@gmail.com",
                password = "rahul@123",
                
            }
        };
    }
}
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace SolidPrinciple.SingleRisposiblityPrinciple
{
    internal class UserManager
    {
        /// <summary>
        ///  The Single Responsibility Principle states that a class should have only one reason to change, meaning it should only have one job or responsibility.
        /// This principle helps to create more maintainable and understandable code by ensuring that each class focuses on a single task.
        /// </summary>
        private readonly UserValidator _validator;
        private readonly UserRepository _repository;
        private readonly UserLogger _logger;

        public UserManager(UserValidator validator, UserRepository repository, UserLogger logger)
        {
            _validator = validator;
            _repository = repository;
            _logger = logger;
        }
        /// <summary>
        /// Creates a new user after validating the username.
        /// </summary>
        /// <param name="username"></param>
        public void CreateUser(string username)
        {
            if (!_validator.IsValid(username))
            {
                _logger.Log("Invalid username");
                return;
            }
            _repository.Save(username);
            _logger.Log($"User created Latest One: {username}");
        }



        //“Earlier, one class was doing validation, persistence, and logging.
        //After applying SRP, each class has only one responsibility.
        //If validation rules change, only UserValidator changes.
        //If logging changes, only UserLogger changes.”





        //Program.cs → usage
        //var validator = new UserValidator();
        //var repository = new UserRepository();
        //var logger = new UserLogger();

        //var userManager = new UserManager(validator, repository, logger);
        //userManager.CreateUser("JohnDoe");

        //Console.ReadLine();


    }
}

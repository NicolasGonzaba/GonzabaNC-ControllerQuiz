using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GonzabaNC_ControllerQuiz.Models;
using GonzabaNC_ControllerQuiz.Services;
using Microsoft.AspNetCore.Mvc;

namespace GonzabaNC_ControllerQuiz.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BestTAsController : ControllerBase
    {
        private readonly BestTAsService aBestTAsService;
        public BestTAsController(BestTAsService bestTAsService)
        {
            aBestTAsService=bestTAsService;
        }


        [HttpGet]
        [Route("AddTwoNumbersController/{num1}/{num2}")]
        public int AddTwoNumbers(int num1, int num2)
        {
            return aBestTAsService.AddTwoNumbers(num1, num2);
        }
         
        [HttpGet]
        [Route("ReverseIt/{variable}")]
        public string ReverseIt(string variable)
        {
          return aBestTAsService.ReverseIt(variable);
        }

        [HttpGet]
        [Route("SayHello/{name}")]
        public string SayHello(string name)
        {
            return aBestTAsService.SayHello(name);
        }

        [HttpPost]
        [Route("SayHelloTwo")]
        public Hello? SayHelloTwo(Hello nameTwo)
        {
            return aBestTAsService.addName(nameTwo);
        }
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using GonzabaNC_ControllerQuiz.Models;

namespace GonzabaNC_ControllerQuiz.Services
{
    public class BestTAsService : IBestTAsService
    {
        public int AddTwoNumbers(int num1, int num2)
        {
            return num1+num2;
        }

        public string ReverseIt(string variable)
        {
            string reverseVariable="";
            for (int i = variable.Length - 1; i >= 0; i--)
                {
                    reverseVariable += variable[i].ToString();
                }
                return reverseVariable; 
        }

        public string SayHello(string name)
        {
            return $"hello {name}";
        }


        List<Hello> aHelloList=new();

        public Hello? addName(Hello newName)
        {
            aHelloList.Add(newName);
            return newName;
        }
    }
}
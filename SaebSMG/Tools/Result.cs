using SaebSMG.Tools.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace SaebSMG.Tools
{
    public class Result
    {
        public bool Success {  get; private set; }
        public EnumTypeStates OperationState { get; private set; }
        public string Message { get; private set; }

        private Result(bool success, EnumTypeStates states, string message)
        {
            Success = success;
            OperationState = states;
            Message = message;
        }

        public static Result Ok(EnumTypeStates state, string msg) { 
            return new Result(true, state, msg);
        }
        public static Result Fail(EnumTypeStates state, string msg)
        {
            return new Result(false, state, msg);
        }
        public override string ToString()
        {
            return $"{OperationState} | {(Success ? "OK" : "FAIL")} | {Message}";
        }

    }
}

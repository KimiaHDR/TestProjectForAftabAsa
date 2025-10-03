namespace test.AllServices.CommonServices.Domain.Config
{
    public class Message
    {
        public static string GetMyRequiredMessage(string propName, string EnglishpropName, string cultureName)
        {
            if(cultureName == "fa")
            {
                return $"{propName} الزامی است.";
            }
            if (cultureName == "en")
            {
                return $"{propName} is required.";
            }
            return $"{propName} is required.";

        }
    }
}

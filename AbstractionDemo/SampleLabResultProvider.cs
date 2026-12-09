public class SampleLabResultProvider : ILabResultProvider
{
    public string GetLabResult(string patientId)
    {
        if (patientId == "P-101")
        {
            return "John Doe | Blood type: O positive";
        }

        return "No lab result found.";
    }
}
ILabResultProvider labResults = new SampleLabResultProvider();

string result = labResults.GetLabResult("P-101");

Console.WriteLine(result);
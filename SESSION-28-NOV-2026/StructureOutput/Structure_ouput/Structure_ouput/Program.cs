
using OpenAI.Chat;

var apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY");

var client = new ChatClient("gpt-4.1-mini", apiKey);

// Six practical structured output examples
var examples = new (string Name, string Prompt)[]
{
    (
        "1. Student Information Extractor",
        """
        Extract student information:
        Rahul Sharma is 22 years old.
        He studies Computer Science and scored 85 marks.

        Return JSON with:
        name, age, course, marks.
        """
    ),
    (
        "2. Resume Information Extractor",
        """
        Extract candidate details:
        Devesh Omar has 15 years of experience in C#,
        .NET, Azure and Generative AI.
        He works as a Technical Lead.

        Return JSON with:
        name, experience, skills, designation.
        """
    ),
    (
        "3. Email Generator",
        """
        Generate a professional email informing Rahul
        that the training session is scheduled for
        Sunday at 10 AM.

        Return JSON with:
        to, subject, body, tone.
        """
    ),
    (
        "4. Customer Sentiment Analysis",
        """
        Analyze this feedback:
        The product is excellent, delivery was fast,
        and customer support was very helpful.

        Return JSON with:
        sentiment, score, keywords, is_complaint.
        """
    ),
    (
        "5. Invoice Data Extractor",
        """
        Extract invoice information:
        Invoice number INV1001.
        Customer Rahul Sharma.
        Product Laptop.
        Quantity 2.
        Price per unit 50000.

        Return JSON with:
        invoice_number, customer, items, total_amount.
        """
    ),
    (
        "6. Medical Report Summary",
        """
        Extract medical report information:
        Hemoglobin is 12.5 g/dL.
        Blood sugar is 110 mg/dL.

        Return JSON with:
        hemoglobin (value and unit),
        blood_sugar (value and unit).
        Do not provide a diagnosis.
        """
    )
};

var options = new ChatCompletionOptions
{
    ResponseFormat = ChatResponseFormat.CreateJsonObjectFormat()
};

for (int i = 0; i < examples.Length; i++)
{
    Console.WriteLine("\n==================================");
    Console.WriteLine(examples[i].Name);
    Console.WriteLine("==================================");

    Console.WriteLine("\nINPUT:");
    Console.WriteLine(examples[i].Prompt);

    var messages = new List<ChatMessage>
    {
        new SystemChatMessage(
            "You are a structured data extraction assistant. " +
            "Return a valid JSON object only. Do not use Markdown."
        ),
        new UserChatMessage(examples[i].Prompt)
    };

    var response = await client.CompleteChatAsync(
        messages, options);

    Console.WriteLine("\nOUTPUT JSON:");
    Console.WriteLine(response.Value.Content[0].Text);
}

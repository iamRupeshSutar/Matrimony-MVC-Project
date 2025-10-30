using Google.Cloud.Dialogflow.V2;
using System;
using System.Threading.Tasks;
using System.Web;
using System.Web.Http;

namespace AnshVivah.Controllers
{
    public class AiChatController : ApiController
    {
        public class ChatMessage
        {
            public string Message { get; set; }
        }

        // Handles POST requests to /api/aichat
        [HttpPost]
        public async Task<IHttpActionResult> Post([FromBody] ChatMessage userMessage)
        {
            if (userMessage == null || string.IsNullOrWhiteSpace(userMessage.Message))
            {
                return BadRequest("Message cannot be empty.");
            }

            try
            {
                var sessionsClient = await SessionsClient.CreateAsync();

                // Generate a unique session ID (instead of using HttpContext.Session)
                string sessionId = Guid.NewGuid().ToString();

                // Your Dialogflow project ID
                var sessionName = new SessionName("ansh-vivah", sessionId);

                var queryInput = new QueryInput
                {
                    Text = new TextInput
                    {
                        Text = userMessage.Message,
                        LanguageCode = "en-US"
                    }
                };

                var response = await sessionsClient.DetectIntentAsync(sessionName, queryInput);
                string botResponse = response.QueryResult.FulfillmentText ?? "Sorry, I didn’t understand that.";

                return Ok(new { reply = botResponse });
            }
            catch (Exception ex)
            {
                return InternalServerError(ex);
            }
        }
    }
}

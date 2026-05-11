using Microsoft.AspNetCore.Mvc;
using My_Resturant.Helper;
using My_Resturant.Implementations.AiServices;

namespace My_Resturant.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AiController : ControllerBase
    {
        //private readonly IngredientAIService _ingredientAIService;
        //private readonly DemandPredictionAIService _demandPredictionAIService;
        //private readonly PricingAIService _pricingAIService;
        private readonly AiRecommendationEmailService _aiRecommendationEmailService;
        //private readonly ReservationAIService _reservationAIService;
        private readonly TokenHelper _tokenHelper;

        public AiController(
            //IngredientAIService ingredientAIService,
            //DemandPredictionAIService demandPredictionAIService,
            //PricingAIService pricingAIService,
            AiRecommendationEmailService aiRecommendationEmailService,
            //ReservationAIService reservationAIService,
            TokenHelper tokenHelper)
        {
            //_ingredientAIService = ingredientAIService;
            //_demandPredictionAIService = demandPredictionAIService;
            //_pricingAIService = pricingAIService;
            _aiRecommendationEmailService = aiRecommendationEmailService;
            //_reservationAIService = reservationAIService;
            _tokenHelper = tokenHelper;
        }

        //[HttpGet("expiring-ingredients")]
        //public async Task<IActionResult> GetExpiringIngredients([FromHeader] string token)
        //{
        //    if (await _tokenHelper.ValidateToken(token, "Admin"))
        //    {
        //        try
        //        {
        //            var result = await _ingredientAIService
        //                .SuggestDishesFromExpiringIngredients();

        //            return Ok(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, new { message = ex.Message, ex.InnerException?.Message });
        //        }
        //    }
        //    else
        //    {
        //        return Unauthorized("You have no access to this service");
        //    }
        //}

        //[HttpGet("predict-orders")]
        //public async Task<IActionResult> PredictOrders([FromHeader] string token)
        //{
        //    if (await _tokenHelper.ValidateToken(token, "Admin"))
        //    {
        //        try
        //        {
        //            var result = await _demandPredictionAIService
        //                .PredictTomorrowDemand();

        //            return Ok(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, new { message = ex.Message, ex.InnerException?.Message });
        //        }
        //    }
        //    else
        //    {
        //        return Unauthorized("You have no access to this service");
        //    }
        //}

        //[HttpGet("suggest-pricing")]
        //public async Task<IActionResult> SuggestPricing([FromHeader] string token)
        //{
        //    if (await _tokenHelper.ValidateToken(token, "Admin"))
        //    {
        //        try
        //        {
        //            var result = await _pricingAIService
        //                .SuggestPricing();

        //            return Ok(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, new { message = ex.Message, ex.InnerException?.Message });
        //        }
        //    }
        //    else
        //    {
        //        return Unauthorized("You have no access to this service");
        //    }
        //}

        [HttpPost("send-recommendations")]
        public async Task<IActionResult> SendRecommendations([FromHeader] string token)
        {
            if (await _tokenHelper.ValidateToken(token, "Admin"))
            {
                try
                {
                    await _aiRecommendationEmailService
                        .SendRecommendations();

                    return Ok("Recommendation emails sent successfully");
                }
                catch (Exception ex)
                {
                    return StatusCode(500, new { message = ex.Message, ex.InnerException?.Message });
                }
            }
            else
            {
                return Unauthorized("You have no access to this service");
            }
        }

        //[HttpGet("predict-missed-reservations")]
        //public async Task<IActionResult> PredictMissedReservations([FromHeader] string token)
        //{
        //    if (await _tokenHelper.ValidateToken(token, "Admin"))
        //    {
        //        try
        //        {
        //            var result = await _reservationAIService
        //                .PredictUpcomingReservations();

        //            return Ok(result);
        //        }
        //        catch (Exception ex)
        //        {
        //            return StatusCode(500, new { message = ex.Message, ex.InnerException?.Message });
        //        }
        //    }
        //    else
        //    {
        //        return Unauthorized("You have no access to this service");
        //    }
        //}
    }
}
using HotelListing.API.Data;
using Microsoft.AspNetCore.Mvc;

// For more information on enabling Web API for empty projects, visit https://go.microsoft.com/fwlink/?LinkID=397860

namespace HotelListing.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class HotelsController : ControllerBase
{
    private static List<Hotel> hotels = [
        new Hotel{Id=1,Name="Protea",Address="Victoria Island",Rating=4.5},
        new Hotel{Id=2,Name="Sheraton",Address="Abuja",Rating=4.6},
        new Hotel{Id=3,Name="Marriott",Address="Abuja",Rating=4.8},
        new Hotel{Id=4,Name="Federal Palace",Address="Victoria Island",Rating=4.1}];


    // GET: api/<HotelsController>
    [HttpGet]
    public ActionResult<IEnumerable<Hotel>> Get()
    {
        return Ok(hotels);
    }

    // GET api/<HotelsController>/5
    [HttpGet("{id}")]
    public ActionResult<Hotel> Get(int id)
    {
        var hotel = hotels.FirstOrDefault(hotel => hotel.Id == id);

        if(hotel is null)
        {
            return NotFound();
        }
        else
        {
            return Ok(hotel);
        }
    }

    // POST api/<HotelsController>
    [HttpPost]
    public ActionResult<Hotel> Post([FromBody] Hotel newHotel)
    {
        if(hotels.Any(hotel => hotel.Id == newHotel.Id))
        {
            return BadRequest("Hotel with this id already exists");
        }

        hotels.Add(newHotel);
        return CreatedAtAction(nameof(Get), new { id = newHotel.Id }, newHotel);
    }

    // PUT api/<HotelsController>/5
    [HttpPut("{id}")]
    public ActionResult Put(int id, [FromBody]Hotel updatedHotel)
    {
        var existingHotel = hotels.FirstOrDefault(hotel => hotel.Id == updatedHotel.Id);
        if(existingHotel is null)
        {
            return NotFound();
        }

        existingHotel.Name = updatedHotel.Name;
        existingHotel.Address = updatedHotel.Address;
        existingHotel.Rating = updatedHotel.Rating;

        return NoContent();
    }

    // DELETE api/<HotelsController>/5
    [HttpDelete("{id}")]
    public ActionResult Delete(int id)
    {
        Hotel? hotel = hotels.FirstOrDefault(hotel => hotel.Id == id);
        if(hotel is null)
        {
            return NotFound(new {message = "Hotel not found"});
        }
        else
        {
            hotels.Remove(hotel);
            return NoContent();
        }

    }
}

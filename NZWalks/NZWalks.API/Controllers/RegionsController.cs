using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using NZWalks.API.CustomActionFilters;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using NZWalks.API.Models.DTOs;
using NZWalks.API.Repositories;

namespace NZWalks.API.Controllers
{

    // https://localhost:1234/api/Regions

    [Route("api/[controller]")]
    [ApiController]
    public class RegionsController : ControllerBase
    {
        private readonly NZWalksDbContext dbContext;
        private readonly IRegionRepository regionRepository;
        private readonly IMapper mapper;

        public RegionsController(NZWalksDbContext dbContext, IRegionRepository regionRepository, IMapper mapper)
        {
           this.dbContext = dbContext;
           this.regionRepository = regionRepository;
           this.mapper = mapper;
        }


        //-- with automapper
        //GET ALL REASONS
        // GET: https://localhost:1234/api/regions
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            //get data from databse domain models
            var regionsDomain = await regionRepository.GetAllAsync();

            //automapper
            return Ok(mapper.Map<List<RegionDto>>(regionsDomain));
        }


        //--- without automapper
        //public async Task<IActionResult> GetAll()
        //{
        //    //get data from databse domain models
        //    var regionsDomain = await regionRepository.GetAllAsync();

        //    // ----map domain models to dtos  ---  moved to autommapper down
        //    var regionsDto = new List<RegionDto>();
        //    foreach (var regionDomain in regionsDomain)
        //        regionsDto.Add(new RegionDto()
        //        {
        //            Id = regionDomain.Id,
        //            Code = regionDomain.Code,
        //            Name = regionDomain.Name,
        //            RegionImageUrl = regionDomain.RegionImageUrl
        //        });

        //    //automapper
        //    return Ok(regionsDto);
        //}


        [HttpGet]
        [Route("{id:Guid}")]

        public async Task<IActionResult> GetById(Guid id)
        {

            //  var region = dbContext.Regions.Find(id);

            var regionDomain = await regionRepository.GetByIdAsync(id);

            if (regionDomain == null)
            {
                return NotFound();
            }

            return Ok(mapper.Map<RegionDto>(regionDomain));
        }

        //public async Task<IActionResult> GetById(Guid id) {

        //    //  var region = dbContext.Regions.Find(id);

        //    var regionDomain = await regionRepository.GetByIdAsync(id);

        //    if (regionDomain == null)
        //    {
        //        return NotFound();
        //    }

        //    // mapping dto

        //    var regionDto = new RegionDto {
        //    Id = regionDomain.Id,
        //    Code = regionDomain.Code,
        //    Name = regionDomain.Name,
        //    RegionImageUrl= regionDomain.RegionImageUrl           
        //    };

        //    return Ok(regionDto);
        //}


        // POST to create new regipon
        //POST: https://localhost:portnumber/api/regions

        [HttpPost]
        [ValidateModel]
        public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto)
        {

                //use domain model to create region
                var regionsDomainmodel = await regionRepository.CreateAsync(mapper.Map<Region>(addRegionRequestDto));

                // map domainmodel back to dto to return

                var regiondto = mapper.Map<RegionDto>(regionsDomainmodel);

                return CreatedAtAction(nameof(GetById), new { id = regiondto.Id }, regiondto);

        }


        //public async Task<IActionResult> Create([FromBody] AddRegionRequestDto addRegionRequestDto) 
        //{

        //    //map or convert dto to domainmodel
        //    var regionsDomainmodel = new Region
        //    {
        //    Code = addRegionRequestDto.Code,
        //    Name = addRegionRequestDto.Name,
        //    RegionImageUrl = addRegionRequestDto.RegionImageUrl
        //    };

        //    //use domain model to create region
        //     regionsDomainmodel = await regionRepository.CreateAsync(regionsDomainmodel);

        //    // map domainmodel back to dto to return

        //    var regiondto = new RegionDto
        //    {
        //        Id = regionsDomainmodel.Id,
        //        Code = regionsDomainmodel.Code,
        //        Name = regionsDomainmodel.Name,
        //        RegionImageUrl = regionsDomainmodel.RegionImageUrl
        //    };

        //    return CreatedAtAction(nameof(GetById), new { id = regiondto.Id }, regiondto);
       
        //}

        // update region
        // PUT: //POST: https://localhost:portnumber/api/regions/{id}
        [HttpPut]
        [Route("{id:Guid}")]
        [ValidateModel]
        public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        {

            //map dto to domain model
          
                var regionDomainModel = mapper.Map<Region>(updateRegionRequestDto);


                regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);


                var regiondto = mapper.Map<RegionDto>(regionDomainModel);

                return Ok(regiondto);

        }

        //public async Task<IActionResult> Update([FromRoute] Guid id, [FromBody] UpdateRegionRequestDto updateRegionRequestDto)
        //{

        //    //map dto to domain model

        //    var regionDomainModel = new Region
        //    {

        //        Code = updateRegionRequestDto.Code,
        //        Name = updateRegionRequestDto.Name,
        //        RegionImageUrl = updateRegionRequestDto.RegionImageUrl
        //    };

        //    regionDomainModel = await regionRepository.UpdateAsync(id, regionDomainModel);

        //    regionDomainModel.Code = updateRegionRequestDto.Code;
        //    regionDomainModel.Name = updateRegionRequestDto.Name;
        //    regionDomainModel.RegionImageUrl = updateRegionRequestDto.RegionImageUrl;

        //    await dbContext.SaveChangesAsync();

        //    var regiondto = new RegionDto
        //    {
        //        Id = regionDomainModel.Id,
        //        Code = regionDomainModel.Code,
        //        Name = regionDomainModel.Name,
        //        RegionImageUrl = regionDomainModel.RegionImageUrl
        //    };

        //    return Ok(regiondto);

        //}


        //delete region
        // DELETE: //POST: https://localhost:portnumber/api/regions/{id}
        [HttpDelete]
        [Route("{id:Guid}")]
        public async Task<IActionResult> Delete([FromRoute] Guid id) 
        { 
    
            var regionDomainModel = await regionRepository.DeleteAsync(id);

            if (regionDomainModel == null)
            {
                return NotFound();
            }

            //return deleted region back to dto

            var regionDto = mapper.Map<RegionDto>(regionDomainModel);   

            return Ok(regionDto);
        }

    }
}

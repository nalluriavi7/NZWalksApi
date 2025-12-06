using AutoMapper;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Query.SqlExpressions;
using NZWalks.API.Data;
using NZWalks.API.Models.Domain;
using System.Data.Common;

namespace NZWalks.API.Repositories
{
    public class SQLWalkRepository : IWalkRepository
    {

        private readonly NZWalksDbContext dbContext;

        public SQLWalkRepository( NZWalksDbContext nZWalksDbContext)
        {
            this.dbContext = nZWalksDbContext;
        }
        public async Task<Walk> CreateAsync(Walk walk)
        {
           await dbContext.Walks.AddAsync(walk);
            await dbContext.SaveChangesAsync();
            return walk;
        }

        public async Task<List<Walk>> GetAllAsync()
        {
            return await dbContext.Walks.Include("Difficulty").Include("Region").ToListAsync();
        }

        public async Task<Walk?> GetByIdAsync(Guid id)
        {
           return await dbContext.Walks.Include("Difficulty").Include("Region").FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Walk> UpdateAsync(Guid id, Walk walk)
        {

           var exsistingWalk = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);
            if(exsistingWalk == null)
            {
                return null;
            }
            exsistingWalk.Name = walk.Name;
            exsistingWalk.Description = walk.Description;
            exsistingWalk.LengthInkm = walk.LengthInkm;
            exsistingWalk.WalkImageUrl = walk.WalkImageUrl; 
            exsistingWalk.DifficultyId = walk.DifficultyId; 
            exsistingWalk.RegionId = walk.RegionId;

            await dbContext.Entry(exsistingWalk).Reference(w => w.Difficulty).LoadAsync();
            await dbContext.Entry(exsistingWalk).Reference(w => w.Region).LoadAsync();


            await dbContext.SaveChangesAsync();
            return exsistingWalk;

        }

        public async Task<Walk?> DeleteAsync(Guid id)
        {
            var existingWalk = await dbContext.Walks.FirstOrDefaultAsync(x => x.Id == id);

            if(existingWalk == null)
            {
                return null;
            }

            dbContext.Walks.Remove(existingWalk);        
            await dbContext.SaveChangesAsync();
            return existingWalk;
        }
    }
}

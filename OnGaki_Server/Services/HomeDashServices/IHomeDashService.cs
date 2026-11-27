using System;
using OnGaki_Server.Helper;
using OnGaki_Server.ModelsDB;
using OnGaki_Server.Services.AlbumServices;
using OnGaki_Server.Services.TrackServices;

namespace OnGaki_Server.Services.HomeDashServices;

public interface IHomeDashService
{
    //Task<Result<List
}

public class HomeDashService : IHomeDashService
{
    private readonly OnGakiDbContext _db;
    private readonly TrackAvailabilityService _trackAvailabilityService;
    private readonly AlbumAvailabilityService _albumAvailabilityService;

    public HomeDashService(OnGakiDbContext db,
        TrackAvailabilityService trackAvailabilityService,
        AlbumAvailabilityService albumAvailabilityService)
    {
        _db = db;
        _trackAvailabilityService = trackAvailabilityService;
        _albumAvailabilityService = albumAvailabilityService;
    }
}

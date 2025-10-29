using Repository.Repositories.Interface;
using Service.DTOs.SliderInfo;
using Service.Services.Interfaces;

namespace Service.Services
{
    public class SliderInfoService : ISliderInfoService
    {
        private readonly ISliderInfoRepository _sliderInfoRepository;
        public SliderInfoService(ISliderInfoRepository sliderInfoRepository)
        {
            _sliderInfoRepository = sliderInfoRepository;
        }
        public Task CreateAsync(SliderInfoCreateDto model)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<SliderInfoDto>> GetAllAsync()
        {
            throw new NotImplementedException();
        }
    }
}
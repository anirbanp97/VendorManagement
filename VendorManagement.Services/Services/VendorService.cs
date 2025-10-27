using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using VendorManagement.Core.DTOs;
using VendorManagement.Core.Entities;
using VendorManagement.Core.Interfaces;

namespace VendorManagement.Services.Services
{
    /// <summary>
    /// VendorService ক্লাস — এখানে ব্যবসায়িক লজিক থাকবে।
    /// এটি IVendorService ইন্টারফেস ইমপ্লিমেন্ট করে।
    /// </summary>
    public class VendorService : IVendorService
    {
        private readonly IVendorRepository _vendorRepository;

        // Dependency Injection এর মাধ্যমে রেপোজিটরি নেয়া হচ্ছে
        public VendorService(IVendorRepository vendorRepository)
        {
            _vendorRepository = vendorRepository;
        }

        // একটি Vendor আইডি দিয়ে রিটার্ন করবে (DTO আকারে)
        public async Task<VendorDto> GetByIdAsync(int id)
        {
            var vendor = await _vendorRepository.GetByIdAsync(id);
            if (vendor == null)
                return null;

            return MapToDto(vendor);
        }

        // সার্চ + পেজিংসহ vendor লিস্ট রিটার্ন করবে
        public async Task<(IEnumerable<VendorDto> Items, int TotalCount)> SearchAsync(VendorSearchDto searchDto)
        {
            // ডাটাবেস থেকে entity রিটার্ন করবে
            var (items, totalCount) = await _vendorRepository.SearchAsync(searchDto, 1, 10);

            // entity -> DTO ম্যাপিং
            var vendorDtos = items.Select(MapToDto).ToList();
            return (vendorDtos, totalCount);
        }

        // নতুন vendor তৈরি
        public async Task<int> CreateAsync(VendorCreateDto createDto)
        {
            var vendor = new Vendor
            {
                VendorCode = createDto.VendorCode,
                VendorName = createDto.VendorName,
                VendorEmail = createDto.VendorEmail,
                VATRegistrationNo = createDto.VATRegistrationNo,
                CountryName = createDto.CountryName,
                GovernmentOfficial = createDto.GovernmentOfficial,
                InteractingWithGovernment = createDto.InteractingWithGovernment,
                VendorActivities = createDto.VendorActivities,
                AddedBy = createDto.AddedBy,
                Status = createDto.Status
            };

            await _vendorRepository.AddAsync(vendor);
            return vendor.VendorId;
        }

        // আপডেট
        public async Task UpdateAsync(int id, VendorCreateDto updateDto)
        {
            var vendor = await _vendorRepository.GetByIdAsync(id);
            if (vendor == null)
                return;

            vendor.VendorCode = updateDto.VendorCode;
            vendor.VendorName = updateDto.VendorName;
            vendor.VendorEmail = updateDto.VendorEmail;
            vendor.VATRegistrationNo = updateDto.VATRegistrationNo;
            vendor.CountryName = updateDto.CountryName;
            vendor.GovernmentOfficial = updateDto.GovernmentOfficial;
            vendor.InteractingWithGovernment = updateDto.InteractingWithGovernment;
            vendor.VendorActivities = updateDto.VendorActivities;
            vendor.AddedBy = updateDto.AddedBy;
            vendor.Status = updateDto.Status;

            await _vendorRepository.UpdateAsync(vendor);
        }

        // মুছে ফেলা
        public async Task DeleteAsync(int id)
        {
            await _vendorRepository.DeleteAsync(id);
        }

        // প্রাইভেট helper: entity থেকে DTO তে map করা
        private static VendorDto MapToDto(Vendor v) => new VendorDto
        {
            VendorId = v.VendorId,
            VendorCode = v.VendorCode,
            VendorName = v.VendorName,
            VendorEmail = v.VendorEmail,
            VATRegistrationNo = v.VATRegistrationNo,
            CountryName = v.CountryName,
            GovernmentOfficial = v.GovernmentOfficial,
            InteractingWithGovernment = v.InteractingWithGovernment,
            VendorActivities = v.VendorActivities,
            AddedBy = v.AddedBy,
            Status = v.Status,
            CreatedAt = v.CreatedAt,
            UpdatedAt = v.UpdatedAt
        };
    }
}

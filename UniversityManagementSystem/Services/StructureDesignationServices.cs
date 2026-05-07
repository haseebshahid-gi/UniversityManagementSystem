using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class StructureDesignationServices
    {
        private readonly IStructureDesignation _roomType;
        public StructureDesignationServices(IStructureDesignation roomType)
        {
            _roomType = roomType;
        }
        public StructureDesignation AddStructureDesignation(StructureDesignationRequestDTO request)
        {
            StructureDesignation roomType = StructureDesignationDTOMapper.StructureDesignationDTOToEntityMapper(request);
            roomType.CreatedAt = DateTime.Now;
            _roomType.Add(roomType);
            _roomType.Save();
            return roomType;
        }
        public List<StructureDesignationResponseDTO> GetAllStructureDesignation()
        {
            List<StructureDesignation> list = _roomType.GetAll().ToList();
            return StructureDesignationDTOMapper.EntitiesToStructureDesignationDTOs(list);
        }
        public bool RemoveStructureDesignation(int? id)
        {
            StructureDesignation subjectType = _roomType.Get(ans => ans.Id == id);
            _roomType.Remove(subjectType);
            _roomType.Save();
            return true;
        }
    }
}

using UniversityManagementSystem.DTOMappers;
using UniversityManagementSystem.DTOs.RequestDTO;
using UniversityManagementSystem.DTOs.ResponseDTO;
using UniversityManagementSystem.Interfaces;
using UniversityManagementSystem.Models;

namespace UniversityManagementSystem.Services
{
    public class CourseSchemeServices
    {
        private readonly ICourseScheme _degree;
        public CourseSchemeServices(ICourseScheme building)
        {
            _degree = building;
        }
        public CourseScheme AddCourseScheme(CourseSchemeRequestDTO request)
        {
            CourseScheme degree = CourseSchemeDTOMapper.CourseSchemeDTOToEntityMapper(request);
            degree.CreatedAt = DateTime.Now;
            _degree.Add(degree);
            _degree.Save();
            return degree;
        }
        public List<CourseSchemeResponseDTO> GetAllCourseScheme()
        {
            List<CourseScheme> list = _degree.GetAll().ToList();
            return CourseSchemeDTOMapper.EntitiesToCourseSchemeDTOs(list);
        }
        public bool RemoveCourseScheme(int? id)
        {
            CourseScheme degree = _degree.Get(ans => ans.Id == id);
            _degree.Remove(degree);
            _degree.Save();
            return true;
        }
    }
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Surveys.Data;
using Surveys.DTOs;
using Surveys.Models;

namespace Surveys.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SurveyAssignmentController : ControllerBase
    {
        private readonly SurveysDbContext _context;

        public SurveyAssignmentController(SurveysDbContext context)
        {
            _context = context;
        }

        [HttpGet("GetSurveyAssignments")]
        public async Task<ActionResult> GetSurveyAssignments()
        {
            var assignments = await _context.SurveyAssignments.ToListAsync();
            return Ok(assignments);
        }

        [HttpGet("GetAssignmentsByEmployee/{employeeId}")]
        public async Task<ActionResult> GetAssignmentsByEmployee(int employeeId)
        {
            // This is what the "My Surveys" screen calls — returns everything
            // assigned to one employee, regardless of status (pending/in-progress/completed).
            var assignments = await _context.SurveyAssignments
                .Where(a => a.EmployeeId == employeeId)
                .Include(a => a.Survey)
                .OrderBy(a => a.DueDate)
                .ToListAsync();

            return Ok(assignments);
        }

        [HttpPost("AddAssignment")]
        public async Task<ActionResult> AddAssignment(SurveyAssignmentDTO dto)
        {
            var survey = await _context.Surveys.FindAsync(dto.SurveyId);
            if (survey == null) return NotFound("Survey not found.");

            if (survey.Status != "active")
            {
                return BadRequest("Surveys can only be assigned once they are active.");
            }

            var employeeExists = await _context.Employees.AnyAsync(e => e.Id == dto.EmployeeId);
            if (!employeeExists) return NotFound("Employee not found.");

            bool alreadyAssigned = await _context.SurveyAssignments
                .AnyAsync(a => a.SurveyId == dto.SurveyId && a.EmployeeId == dto.EmployeeId);
            if (alreadyAssigned)
            {
                return BadRequest("This survey is already assigned to this employee.");
            }

            var now = DateTime.UtcNow;

            var assignment = new SurveyAssignment
            {
                SurveyId = dto.SurveyId,
                EmployeeId = dto.EmployeeId,
                AssignedDate = now,
                DueDate = dto.DueDate,
                Status = "pending",
            };

            _context.SurveyAssignments.Add(assignment);

            // FR3.2 — notify the employee that a new survey has been assigned.
            _context.Notifications.Add(new Notification
            {
                EmployeeId = dto.EmployeeId,
                Message = $"You've been assigned a new survey: \"{survey.Title}\". Due {dto.DueDate:MMM d, yyyy}.",
                Type = "assignment",
                SentAt = now,
                IsRead = false,
            });

            await _context.SaveChangesAsync();

            return Ok(assignment);
        }

        [HttpPost("AssignByBranch/{surveyId}/{branchId}")]
        public async Task<ActionResult> AssignByBranch(int surveyId, int branchId, [FromBody] DateTime dueDate)
        {
            var survey = await _context.Surveys.FindAsync(surveyId);
            if (survey == null) return NotFound("Survey not found.");

            if (survey.Status != "active")
            {
                return BadRequest("Surveys can only be assigned once they are active.");
            }

            var branchExists = await _context.Branches.AnyAsync(b => b.Id == branchId);
            if (!branchExists) return NotFound("Branch not found.");

            // Employee's global query filter (!IsDeleted) already excludes soft-deleted employees.
            var employeeIds = await _context.Employees
                .Where(e => e.BranchId == branchId)
                .Select(e => e.Id)
                .ToListAsync();

            if (employeeIds.Count == 0)
            {
                return BadRequest("This branch has no active employees to assign the survey to.");
            }

            // Skip anyone already assigned, so this is safe to run more than once
            // (e.g. if new employees joined the branch after the first assignment run).
            var alreadyAssignedIds = await _context.SurveyAssignments
                .Where(a => a.SurveyId == surveyId && employeeIds.Contains(a.EmployeeId))
                .Select(a => a.EmployeeId)
                .ToListAsync();

            var toAssign = employeeIds.Except(alreadyAssignedIds).ToList();
            var now = DateTime.UtcNow;

            var newAssignments = toAssign.Select(employeeId => new SurveyAssignment
            {
                SurveyId = surveyId,
                EmployeeId = employeeId,
                AssignedDate = now,
                DueDate = dueDate,
                Status = "pending",
            }).ToList();

            _context.SurveyAssignments.AddRange(newAssignments);

            // FR3.2 — notify every newly-assigned employee.
            var notifications = toAssign.Select(employeeId => new Notification
            {
                EmployeeId = employeeId,
                Message = $"You've been assigned a new survey: \"{survey.Title}\". Due {dueDate:MMM d, yyyy}.",
                Type = "assignment",
                SentAt = now,
                IsRead = false,
            }).ToList();

            _context.Notifications.AddRange(notifications);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                assignedCount = newAssignments.Count,
                skippedAlreadyAssigned = alreadyAssignedIds.Count
            });
        }

        [HttpPost("AssignByDepartment/{surveyId}/{departmentId}")]
        public async Task<ActionResult> AssignByDepartment(int surveyId, int departmentId, [FromBody] DateTime dueDate)
        {
            var survey = await _context.Surveys.FindAsync(surveyId);
            if (survey == null) return NotFound("Survey not found.");

            if (survey.Status != "active")
            {
                return BadRequest("Surveys can only be assigned once they are active.");
            }

            var departmentExists = await _context.Departments.AnyAsync(d => d.Id == departmentId);
            if (!departmentExists) return NotFound("Department not found.");

            var employeeIds = await _context.Employees
                .Where(e => e.DepartmentId == departmentId)
                .Select(e => e.Id)
                .ToListAsync();

            if (employeeIds.Count == 0)
            {
                return BadRequest("This department has no active employees to assign the survey to.");
            }

            var alreadyAssignedIds = await _context.SurveyAssignments
                .Where(a => a.SurveyId == surveyId && employeeIds.Contains(a.EmployeeId))
                .Select(a => a.EmployeeId)
                .ToListAsync();

            var toAssign = employeeIds.Except(alreadyAssignedIds).ToList();
            var now = DateTime.UtcNow;

            var newAssignments = toAssign.Select(employeeId => new SurveyAssignment
            {
                SurveyId = surveyId,
                EmployeeId = employeeId,
                AssignedDate = now,
                DueDate = dueDate,
                Status = "pending",
            }).ToList();

            _context.SurveyAssignments.AddRange(newAssignments);

            // FR3.2 — notify every newly-assigned employee.
            var notifications = toAssign.Select(employeeId => new Notification
            {
                EmployeeId = employeeId,
                Message = $"You've been assigned a new survey: \"{survey.Title}\". Due {dueDate:MMM d, yyyy}.",
                Type = "assignment",
                SentAt = now,
                IsRead = false,
            }).ToList();

            _context.Notifications.AddRange(notifications);

            await _context.SaveChangesAsync();

            return Ok(new
            {
                assignedCount = newAssignments.Count,
                skippedAlreadyAssigned = alreadyAssignedIds.Count
            });
        }
        [HttpPost("StartSurvey/{assignmentId}")]
        public async Task<ActionResult> StartSurvey(int assignmentId)
        {
            var assignment = await _context.SurveyAssignments.FindAsync(assignmentId);
            if (assignment == null) return NotFound("Assignment not found.");

            if (assignment.Status != "pending")
            {
                return BadRequest($"Survey cannot be started — current status is '{assignment.Status}'.");
            }

            var survey = await _context.Surveys.FindAsync(assignment.SurveyId);
            if (survey == null) return NotFound("Survey not found.");

            // FR3.4 — lazily enforce the deadline: block starting a survey past its EndDate,
            // and flip its status to closed so it stops showing as active elsewhere too.
            if (DateTime.UtcNow > survey.EndDate)
            {
                if (survey.Status != "closed")
                {
                    survey.Status = "closed";
                    survey.LastUpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();
                }
                assignment.Status = "expired";
                await _context.SaveChangesAsync();

                return BadRequest("This survey's deadline has passed and it is now closed.");
            }

            assignment.Status = "in-progress";

            var response = new SurveyResponse
            {
                SurveyId = assignment.SurveyId,
                EmployeeId = assignment.EmployeeId,
                StartedAt = DateTime.UtcNow,
                SubmittedAt = null,
            };

            _context.SurveyResponses.Add(response);
            await _context.SaveChangesAsync();

            return Ok(response);
        }

        [HttpPost("SubmitSurvey/{assignmentId}")]
        public async Task<ActionResult> SubmitSurvey(int assignmentId)
        {
            var assignment = await _context.SurveyAssignments.FindAsync(assignmentId);
            if (assignment == null) return NotFound("Assignment not found.");

            if (assignment.Status != "in-progress")
            {
                return BadRequest($"Survey cannot be submitted — current status is '{assignment.Status}'.");
            }

            var response = await _context.SurveyResponses
                .Where(r => r.SurveyId == assignment.SurveyId && r.EmployeeId == assignment.EmployeeId)
                .OrderByDescending(r => r.StartedAt)
                .FirstOrDefaultAsync();

            if (response == null) return NotFound("No in-progress response found for this assignment.");

            // FR4.2 — every question in the survey must be answered before submission.
            var allQuestionIds = await _context.Questions
                .Where(q => q.SurveyId == assignment.SurveyId)
                .Select(q => q.Id)
                .ToListAsync();

            var answeredQuestionIds = await _context.Answers
                .Where(a => a.SurveyResponseId == response.Id)
                .Select(a => a.QuestionId)
                .ToListAsync();

            var unansweredQuestionIds = allQuestionIds.Except(answeredQuestionIds).ToList();

            if (unansweredQuestionIds.Count > 0)
            {
                return BadRequest(new
                {
                    error = "All questions must be answered before submitting.",
                    unansweredQuestionCount = unansweredQuestionIds.Count,
                    unansweredQuestionIds
                });
            }

            assignment.Status = "completed";
            response.SubmittedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();
            return Ok(response);
        }
    }
}
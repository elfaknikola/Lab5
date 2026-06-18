package com.example.lab5.data.repository

import com.example.lab5.data.Exam
import com.example.lab5.data.Student
import com.example.lab5.data.remote.StudentApiService
import com.example.lab5.data.remote.dto.CreateExamDto
import com.example.lab5.data.remote.dto.CreatePassedExamDto
import com.example.lab5.data.remote.dto.CreateStudentDto

class StudentRepository(
    private val api: StudentApiService
) {
    suspend fun getStudents(): List<Student> {
        return api.getStudents()
    }

    suspend fun getExams(): List<Exam> {
        return api.getExams()
    }

    suspend fun addStudent(
        studentNumber: String,
        firstName: String,
        lastName: String,
        yearOfAdmission: Int
    ) {
        api.addStudent(
            CreateStudentDto(
                studentNumber = studentNumber,
                firstName = firstName,
                lastName = lastName,
                yearOfAdmission = yearOfAdmission
            )
        )
    }

    //TODO: Add Exam function

    suspend fun addPassedExam(
        studentId: Int,
        examId: Int,
        grade: Int
    ) {
        api.addPassedExam(
            studentId = studentId,
            passedExam = CreatePassedExamDto(
                examId = examId,
                grade = grade
            )
        )
    }
}
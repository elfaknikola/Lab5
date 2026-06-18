package com.example.lab5.data.remote

import com.example.lab5.data.Exam
import com.example.lab5.data.Student
import com.example.lab5.data.remote.dto.CreateExamDto
import com.example.lab5.data.remote.dto.CreatePassedExamDto
import com.example.lab5.data.remote.dto.CreateStudentDto
import retrofit2.http.Body
import retrofit2.http.GET
import retrofit2.http.POST
import retrofit2.http.Path

interface StudentApiService {

    @GET("api/students")
    suspend fun getStudents(): List<Student>

    @POST("api/students")
    suspend fun addStudent(
        @Body student: CreateStudentDto
    ): Student

    @GET("api/exams")
    suspend fun getExams(): List<Exam>

    //TODO: Add exam method as POST method

    @POST("api/students/{studentId}/passed-exams")
    suspend fun addPassedExam(
        @Path("studentId") studentId: Int,
        @Body passedExam: CreatePassedExamDto
    )
}
package com.example.lab5

import androidx.compose.runtime.mutableStateOf
import androidx.lifecycle.ViewModel
import androidx.lifecycle.viewModelScope
import com.example.lab5.data.Exam
import com.example.lab5.data.Student
import com.example.lab5.data.repository.StudentRepository
import kotlinx.coroutines.launch

class StudentViewModel(
    private val repository: StudentRepository
) : ViewModel() {

    var students = mutableStateOf<List<Student>>(emptyList())
        private set

    var exams = mutableStateOf<List<Exam>>(emptyList())
        private set

    var selectedStudentId = mutableStateOf<Int?>(null)
        private set

    var isLoading = mutableStateOf(false)
        private set

    var errorMessage = mutableStateOf<String?>(null)
        private set

    init {
        loadInitialData()
    }

    private fun loadInitialData() {
        loadStudents()
        loadExams()
    }

    fun loadStudents() {
        viewModelScope.launch {
            try {
                isLoading.value = true
                students.value = repository.getStudents()
                errorMessage.value = null
            } catch (e: Exception) {
                errorMessage.value = e.message ?: "Failed to load students."
            } finally {
                isLoading.value = false
            }
        }
    }

    fun loadExams() {
        viewModelScope.launch {
            try {
                isLoading.value = true
                exams.value = repository.getExams()
                errorMessage.value = null
            } catch (e: Exception) {
                errorMessage.value = e.message ?: "Failed to load exams."
            } finally {
                isLoading.value = false
            }
        }
    }

    fun selectStudent(student: Student) {
        selectedStudentId.value = student.id
    }

    fun addStudent(
        studentNumber: String,
        firstName: String,
        lastName: String,
        yearOfAdmission: Int
    ) {
        viewModelScope.launch {
            try {
                repository.addStudent(
                    studentNumber = studentNumber,
                    firstName = firstName,
                    lastName = lastName,
                    yearOfAdmission = yearOfAdmission
                )
                loadStudents()
                errorMessage.value = null
            } catch (e: Exception) {
                errorMessage.value = e.message ?: "Failed to add student."
            }
        }
    }

    //TODO: Implement add exam function

    fun addPassedExamToSelectedStudent(
        exam: Exam,
        grade: Int
    ) {
        val studentId = selectedStudentId.value ?: return

        viewModelScope.launch {
            try {
                repository.addPassedExam(
                    studentId = studentId,
                    examId = exam.id,
                    grade = grade
                )
                loadStudents()
                errorMessage.value = null
            } catch (e: Exception) {
                errorMessage.value = e.message ?: "Failed to add passed exam."
            }
        }
    }
}
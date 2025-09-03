# Simple Clinic API

A robust and scalable API for managing a simple clinic system, designed to handle patient, doctor, appointment, and medical record data. This project is built with modern .NET technologies and follows best practices in software architecture.

## 🚀 Key Features

* **Patients Management**: Store and manage patient information including personal details and contact information.
* **Doctors Management**: Handle doctor details, including specialization and contact information.
* **Appointments**: Schedule and manage appointments, with a clear status system (Pending, Confirmed, Completed, Canceled, Rescheduled, No Show).
* **Medical Records**: Maintain detailed medical records for each patient's visit, including diagnosis and prescribed medications.
* **Prescriptions**: Manage prescriptions with details on dosage, frequency, and special instructions.
* **Payments**: Track payments for each appointment.
* **Authentication & Authorization**: Secure API access using **JWT-based authentication** with role-based access control.
* **Dashboard Statistics**: Retrieve key statistics about appointments and doctors.

## 🛠️ Technologies & Architecture

### **Core Technologies:**

* **ASP.NET Core API**: The foundational framework for building the API.
* **Entity Framework Core**: An ORM (Object-Relational Mapper) for seamless data interaction.
* **SQL Server**: The primary database used to store all project data.
* **LINQ**: Used for powerful and efficient querying of data.
* **JWT (JSON Web Token)**: Used for secure authentication and authorization.
* **In-Memory Caching**: Implemented to improve performance by caching frequently accessed data.
* **Email Sending**: Functionality to send email notifications.

### **Architectural Pattern:**

The project is structured to ensure maintainability, testability, and scalability. It adheres to a layered architecture:

* **Repository Pattern**: Isolates data access logic, making the code more modular and easier to test.
* **Unit of Work Pattern**: Manages transactions and ensures data consistency across multiple repositories.
* **Service Layer**: Contains the business logic and orchestrates operations between the controllers and the repositories.

## 🔗 API Endpoints

The API provides a comprehensive set of endpoints to interact with the system. Below is a high-level overview of the main resource endpoints.

### **Appointments**
* `POST /api/Appointments`: Create a new appointment.
* `GET /api/Appointments/GetAllAppointment`: Retrieve all appointments.
* `GET /api/Appointments/{AppointmentId}`: Get a specific appointment by ID.
* `DELETE /api/Appointments/{AppointmentId}`: Delete an appointment.
* `PUT /api/Appointments/{AppointmentId}`: Update an appointment.
* `GET /api/Appointments/TodayAppointment`: Get all appointments scheduled for today.
* `PUT /api/Appointments/UpdateAppointmentStatus/{appointmentId}/{status}`: Update the status of an appointment.

### **Doctors**
* `GET /api/Doctors`: Get a list of all doctors.
* `POST /api/Doctors`: Add a new doctor.
* `GET /api/Doctors/{DoctorId}`: Get a doctor by their ID.
* `DELETE /api/Doctors/{DoctorId}`: Delete a doctor.

### **Patients**
* `GET /api/Patients`: Retrieve a list of all patients.
* `POST /api/Patients`: Add a new patient.
* `GET /api/Patients/{Patientid}`: Get a patient by ID.
* `DELETE /api/Patients/{id}`: Delete a patient.
* `PUT /api/Patients/{id}`: Update patient information.

### **Medical Records**
* `GET /api/MedicalRecords/AllRecordsForPatient/{PatientId}`: Retrieve all medical records for a specific patient.
* `POST /api/MedicalRecords/{appointmnetId}`: Create a new medical record for an appointment.
* `GET /api/MedicalRecords/FindMedicalRecordById/{medicalRecordId}`: Get a medical record by its ID.
* `DELETE /api/MedicalRecords/DeleteMedicalRecord/{medicalRecordId}`: Delete a medical record.
* `PUT /api/MedicalRecords/UpdateMedicalRecord/{medicalRecordId}`: Update a medical record.
* `GET /api/MedicalRecords/GeneratePDFMedicalRecord/{medicalRecordId}`: Generate a PDF for a medical record.

### **Prescriptions**
* `POST /api/Prescriptions`: Create a new prescription.
* `GET /api/Prescriptions/GetAllPresciption`: Retrieve all prescriptions.
* `GET /api/Prescriptions/GetPresciptionByMedicalRecordId/{MedicalRecordId}`: Get a prescription associated with a medical record.
* `DELETE /api/Prescriptions/DeletePresciption/{presciptionId}`: Delete a prescription.
* `PUT /api/Prescriptions/UpdatePresciption/{presciptionId}`: Update a prescription.

## 🤝 Contribution

Feel free to fork the repository, open issues, and submit pull requests.
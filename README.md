University Room Booking System

1. Project Overview

The University Room Booking System is a C# console application developed to manage university rooms and lecturer bookings.
The application allows users to view, search, sort, and select suitable rooms, create bookings, and manage booking information. It demonstrates object-oriented programming principles, data persistence, validation, and error handling.

2. Main Features

* View all available university rooms
* Search rooms by room ID or name
* Sort rooms by capacity using Bubble Sort
* Find suitable rooms based on capacity and required equipment
* Create room bookings for lecturers
* View all bookings
* Search bookings by booking ID
* Prevent overlapping room bookings
* Validate booking details and future booking times
* Save and load room and booking data using JSON
* Log system events and errors
* Handle invalid data and exceptions

3. Object-Oriented Design
The application uses several object-oriented programming principles.

Encapsulation
Room and booking information is managed through classes, with validation applied to data where appropriate.

Inheritance
The abstract Room class provides shared properties and behavior for different room types.

The following classes inherit from Room:

* StandardRoom
* ComputerLab
* LectureTheatre

Polymorphism
Different room types can provide their own implementations of room details display functionality through method overriding.

Abstraction
The abstract Room class defines common room information and behavior while allowing specialized room types to implement their own details.

Interfaces
The IBookable interface defines the room availability checking operation. BookingService implements this interface.

4. Application Structure

Component	Responsibility
Program:	Displays the console menu and handles user interaction
Room:	Abstract base class for university rooms
StandardRoom:	Represents a standard university room
ComputerLab:	Represents a computer laboratory
LectureTheatre:	Represents a lecture theatre
Booking:	Stores booking information
BookingData:	Supports booking data persistence
IBookable:	Defines room availability checking
RoomService:	Manages room searching, sorting, and suitability
BookingService:	Manages booking creation and availability
DataService:	Saves and loads data using JSON
Logger:	Records system events and errors

5. Running the Application

Requirements
* Visual Studio 2026 or a compatible IDE
* .NET 10 SDK

Instructions

1. Extract the project files.
2. Open UniversityRoomBookingSystem.slnx in Visual Studio.
3. Build the solution.
4. Run the application.
5. Use the console menu to select the required operation.

On the first run, the application creates three sample rooms.

6. Menu Options

1. View rooms
2. Search by room ID
3. Search by room name
4. Sort rooms by capacity
5. Find rooms by capacity and equipment
6. Create a booking
7. View bookings
8. Search booking by ID
9. Exit

7. Booking Validation

The application validates booking information to help maintain correct booking records.

* Booking times must be in the future.
* The booking end time must be later than the start time.
* Required booking information must be valid.
* A room cannot have overlapping bookings.
* The selected room must exist.

Invalid booking requests are rejected and the user is informed.

8. Data Persistence

Room and booking information is stored using JSON files.
The DataService class is responsible for saving and loading application data.
Room type information is stored so that the correct room objects can be reconstructed when loading JSON data.
Booking information is stored using a BookingData data transfer object.
Data files are stored in the application’s output directory under the Data folder.

9. Logging and Exception Handling

The application includes exception handling to manage invalid data and unexpected errors.
The Logger class records system information and errors in a log file.
Log files are stored in the application’s output directory under the Logs folder.

10. Testing

The application has been manually tested using the console interface.
Example test scenarios include:

Test	                         Expected Result
View rooms	               - Displays the available rooms
Search by room ID	       - Finds the matching room
Search by room name	       - Finds the matching room
Sort by capacity	       - Displays rooms in capacity order
Find suitable room	       - Returns rooms matching capacity and equipment requirements
Create valid booking       - Creates and stores a booking
Create overlapping booking - Rejects the booking
View bookings	           - Displays saved bookings
Search booking by ID	   - Finds the matching booking
Invalid booking details	   - Rejects invalid information

11. Conclusion

The University Room Booking System demonstrates the use of C# and object-oriented programming to develop a practical room management application.
It combines room management, booking validation, searching, sorting, JSON persistence, exception handling, and logging into a structured console-based system.
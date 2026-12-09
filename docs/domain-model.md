## Domain Model for Resurskollen
- Each piece of equipment belongs to one category and is kept at one location. Each loan request refers to exactly one piece of equipment. The same item can have multiple loan requests over time.

## First Class
  
We’re starting with Equipment because we can use it in the console exercise to display fictional equipment. The first version has three properties: EquipmentId, Name, and Status. The constructor Equipment(int equipmentId, string name, string status) takes these values and stores them in the object. The model sketch also includes category and location for future development.
Business Rule and Expected Behaviour
A loan period can last up to 14 calendar days, counting both the start date and the end date.
| Loan period | Number of days | Expected result |
| ----------- | -------------- | --------------- |
| 1–14 March   | 14  |  The date validation accepts the period. |
| 1–15 March   | 15  |  The date validation rejects the period and tells the visitor that the maximum is 14 days. |



The sketch shows how we plan to develop the model. The table describes the expected behaviour once date validation is implemented.





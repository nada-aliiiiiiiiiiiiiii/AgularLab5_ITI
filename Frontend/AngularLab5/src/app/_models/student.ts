export class Student {
  constructor(
    public id:number,
    public firstName: string = '',
    public lastName: string = '',
    public gpa: number = 0,
    public grade: number = 0,
    public department_ID: number = 0,
    public subjects_IDs: number[] = []
  ) {}
}

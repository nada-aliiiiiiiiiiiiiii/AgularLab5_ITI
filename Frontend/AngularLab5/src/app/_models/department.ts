import { SubjectInfo } from "./SubjectInfo";

export class Department 
{
  constructor(

    public department_name: string = '',
    public subjects_IDs: number[] = []
  ) {}
}
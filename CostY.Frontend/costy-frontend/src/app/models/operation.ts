import { AccountDto } from "./account";
import { CategoryDto } from "./category";

export interface OperationDto {
    id: string;
    amount: number;
    account: AccountDto;
    category: CategoryDto;
    createdDate: Date;
}
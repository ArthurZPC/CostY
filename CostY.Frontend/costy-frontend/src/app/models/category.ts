import { CategoryType } from "./categoryType";

export interface CategoryDto {
    id: number;
    name: string;
    type: CategoryType;
}
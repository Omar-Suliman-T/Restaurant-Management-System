// interFaces/Ingrediants.ts
export interface ingrediant {
  id: number;
  name: string;
  unit: string | null;
  image: string | null;
  costPerUnit: number;
  availableQuantity: number;
  expiryDate: Date;
  isActive: boolean;
  creationDate: Date;
  modificationDate: Date;
}

export interface editIngrediant {
  name: string | null;
  unit: string | null;
  isActive: boolean | null;
  expiryDate: Date | null;
  costPerUnit: number | null;
  availableQuantity: number | null;
}

export interface addIngrediant {
  name: string;
  unit: string;
  expiryDate: Date;
  availableQuantity: number;
  image?: File;
}

export interface CreateOrUpdateItemIngredinatDTOs{
  ingrediantId:number,
  requiredQuanttiy:number
}

export interface GetItemIngrediantDTOs{
  ingrediantId:number,
  ingrediantName:string,
  requiredQuanttiy:number,
  availableQuantity:number,
  expiryDate:Date
}

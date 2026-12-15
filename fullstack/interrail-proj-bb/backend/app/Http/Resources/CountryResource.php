<?php

namespace App\Http\Resources;

use Illuminate\Http\Request;
use Illuminate\Http\Resources\Json\JsonResource;

class CountryResource extends JsonResource
{
    /**
     * Transform the resource into an array.
     *
     * @return array<string, mixed>
     */
    public function toArray(Request $request): array
    {
        return [
            "id" => $this->id,
            "name" => $this->name,
            "category" => $this->category,
            "description" => $this->description,
            "flag_image" => $this->flag_image,
            "hero_image" => $this->hero_image,
            "is_region" => $this->is_region,
            "passes" => PassResource::collection($this->whenLoaded("passes")),
        ];
    }
}
